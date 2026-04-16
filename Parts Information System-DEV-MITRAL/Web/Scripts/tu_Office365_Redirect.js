// Create the main myMSALObj instance
// configuration parameters are located at authConfig.js
const myMSALObj = new msal.PublicClientApplication(msalConfig);

let o365_User = "";

/**
 * A promise handler needs to be registered for handling the
 * response returned from redirect flow. For more information, visit:
 * https://github.com/AzureAD/microsoft-authentication-library-for-js/blob/dev/lib/msal-browser/docs/acquire-token.md
 */
myMSALObj.handleRedirectPromise()
    .then(handleResponse)
    .catch((error) => {
        console.error(error);
    });

function selectAccount () {

    /**
     * See here for more info on account retrieval: 
     * https://github.com/AzureAD/microsoft-authentication-library-for-js/blob/dev/lib/msal-common/docs/Accounts.md
     */

    const currentAccounts = myMSALObj.getAllAccounts();

    if (currentAccounts.length === 0) {
        return;
    } else if (currentAccounts.length > 1) {
        // Add your account choosing logic here
        console.warn("Multiple accounts detected.");
    } else if (currentAccounts.length === 1) {
        o365_User = currentAccounts[0].username;
        processUser(o365_User);
    }
}

function handleResponse(response) {
	console.log(new Date().toISOString() + ' handleResponse');
	
    if (response !== null) {
        o365_User = response.account.username;
        processUser(o365_User);
    } else {
        selectAccount();
    }
	
	console.log(new Date().toISOString() + ' handleResponse - ' + o365_User);
	
	getTokenRedirect(loginRequest)
        .then(response => {
			if (response)
			{
				signIn_Application(response.accessToken);
			}
        }).catch(error => {
            console.error(error);
        });
}

function signIn() {

    /**
     * You can pass a custom request object below. This will override the initial configuration. For more information, visit:
     * https://github.com/AzureAD/microsoft-authentication-library-for-js/blob/dev/lib/msal-browser/docs/request-response-object.md#request
     */
	
	console.log(new Date().toISOString() + ' signIn() - Begin');
	
    myMSALObj.loginRedirect(loginRequest);
	
	console.log(new Date().toISOString() + ' signIn() - End');
}

function signOut() {

    /**
     * You can pass a custom request object below. This will override the initial configuration. For more information, visit:
     * https://github.com/AzureAD/microsoft-authentication-library-for-js/blob/dev/lib/msal-browser/docs/request-response-object.md#request
     */

    const logoutRequest = {
        account: myMSALObj.getAccountByUsername(o365_User),
        postLogoutRedirectUri: msalConfig.auth.postLogoutRedirectUri + '?d=application',
    };

    myMSALObj.logoutRedirect(logoutRequest);
}

function getTokenRedirect(request) {
    /**
     * See here for more info on account retrieval: 
     * https://github.com/AzureAD/microsoft-authentication-library-for-js/blob/dev/lib/msal-common/docs/Accounts.md
     */
    request.account = myMSALObj.getAccountByUsername(o365_User);

	
    return myMSALObj.acquireTokenSilent(request)
        .catch(error => {
            console.warn("silent token acquisition fails. acquiring token using redirect");
            if (error instanceof msal.InteractionRequiredAuthError) {
                // fallback to interaction when silent call fails
                return myMSALObj.acquireTokenRedirect(request);
            } else {
                console.warn(error);   
            }
        });
}

function processUser(user){}

function login_if_Necessary(loginPage){
	selectAccount();
	
	if (o365_User == ""){
		let currentPage = window.location;
		window.location = loginPage + '?returnURL=' + currentPage;
	}
}

function after_Access_O365(data, endpoint){}

function getParameterByName(name, url) {
	if (!url) url = window.location.href;
	name = name.replace(/[\[\]]/g, "\\$&");
	var regex = new RegExp("[?&]" + name + "(=([^&#]*)|&|#|$)"),
		results = regex.exec(url);
	if (!results) return null;
	if (!results[2]) return '';
	return decodeURIComponent(results[2].replace(/\+/g, " "));
}

function signIn_Application(accessToken){
	let url = baseUrl + "Authentication365/Validate";
	//let url = "https://graph.microsoft.com/v1.0/me";

	$.ajax({
		url: url,
		method: 'GET',
		headers: {
			'Accept': 'application/json',
			'Authorization': 'Bearer ' + accessToken
		},
		async: false,
		contentType: "application/json;",
		success: function (response) {
			signIn_Application_callback(response);
		},
		error: function (err) {
			//alert(err);
		}
	});
}

// function signIn_Application_callback(res) {
    // if (res.startsWith('success|')) {
        // window.location = msalConfig.auth.redirectUri;
	// }else{
        // console.log('GAGAL');
	// }
// }

function signIn_Application_callback(res) {
    if (res == 'success|'){
        // tidak punya email
        // lakukan Redirect ke Page khusus
        window.location = 'https://tmtgroup.sharepoint.com/sites/portal_trakindo/Application/SitePages/ApplicationCatalog.aspx#';
        return;
    }
    if (res.startsWith('success|')) {
        // success|{something}
        // lakukan Redirect Halaman "Utama"
        window.location = msalConfig.auth.redirectUri;
	}else{
        console.log('GAGAL');
	    //window.location = 'https://tmtgroup.sharepoint.com/sites/portal_trakindo/Application/SitePages/ApplicationCatalog.aspx#';
        return;	
	}
}

function signOut_Application(){
	let result = '';

	let url = baseUrl + "Authentication365/Logout";

	$.ajax({
		url: url,
		method: 'GET',
		async: false,
		contentType: "application/json;",
		success: function (response) {
			result = response;
		},
		error: function (err) {
			//alert(err);
		}
	});

	return result;
}
	
	