const swalfire = {
    question: function (param) {
        param.title = param.title || "APPROVE CONFIRMATION";
        param.body = param.body || "Are you sure to proceed this<br/> document?";
        param.icon = "question";
        return this.fire(param, {
            width: 400,
            showCancelButton: true,
            animation: false,
            iconHtml: '?',
            confirmButtonColor: "#f2bf11",
            cancelButtonColor: "#BDBDBD",
            confirmButtonText: "YES",
            cancelButtonText: "NO",
            allowOutsideClick: false
        });
    },
    submit: function (param) {
        param.title = param.title || "SUBMIT CONFIRMATION";
        param.body = param.body || "Are you sure to submit this<br/> document?";
        param.icon = "question";
        return this.fire(param, {
            width: 400,
            showCancelButton: true,
            animation: false,
            iconHtml: '<i class="fa-solid fa-paper-plane"></i>',
            confirmButtonColor: "#7f7f7f",
            cancelButtonColor: "#BDBDBD",
            confirmButtonText: "YES",
            cancelButtonText: "NO",
            customClass: {
                icon: 'swal2-submit'
            },
            allowOutsideClick: false
        });
    },
    error: function (param) {
        param.title = param.title || "FAILURE !";
        param.body = param.body || "Data failure, can not proceed this Document?";
        param.icon = "error";
        return this.fire(param, {
            width: 400,
            showCancelButton: false,
            iconHtml: '<i class="fa-solid fa-xmark"></i>',
            confirmButtonColor: "#ff5050",
            confirmButtonText: "OK"
        });
    },
    success: function (param) {
        param.title = param.title || "SUCCESS !";
        param.body = param.body || "Data Has Been Confirmed";
        param.icon = "warning";
        return this.fire(param, {
            width: 400,
            animation: false,
            iconHtml: '<i class="fa-solid fa-check"></i>',
            showCancelButton: false,
            confirmButtonColor: "#92d050",
            confirmButtonText: "OK"
        });
    },
    success2: function (param) {
        param.title = param.title || "REJECTED !";
        param.body = param.body || "Data Has Been Rejected";
        param.icon = "info";
        return this.fire(param, {
            width: 400,
            animation: false,
            iconHtml: '<i class="fa-solid fa-check"></i>',
            showCancelButton: false,
            confirmButtonColor: "#59b1f0",
            confirmButtonText: "OK"
        });
    },
    textarea: function (param) {
        param.body = param.body || "Type your message here";

        return Swal.fire({
            width: 525,
            input: "textarea",
            animation: false,
            iconHtml: '<i class="fa-regular fa-note-sticky"></i>',
            inputPlaceholder: `${param.body} ...`,
            inputAttributes: {
                "aria-label": param.body
            },
            confirmButtonColor: "#58adbf",
            confirmButtonText: "OK",
            customClass: {
                popup: 'swal2-textarea'
            },
            allowOutsideClick: false
        })
    },
    fire: function (param, options) {
        
        options.title = "";
        options.html = `<div class="swal2-html-container-inside"><h3>${param.title}</h3><p>${param.body}</p></div>`;
        options.icon = param.icon;

        return Swal.fire(options)
    }
}