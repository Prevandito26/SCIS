function deletepopup(d) {
    swalfire.success({ 
        title: "SUCCESS !", body: 'Data Updated SuccessFully' 
    }).then((result) => {
        $("[name=refresh]").trigger('click');
    });
}