
function validaSearchFormCE() {
    $("#div_InformacionCE").html("");

    var valido = $("#NUMERO_DOCUMENTO_CE").val() && $("#NUMERO_DOCUMENTO_CE").val();

    $.blockUI({ message: '<img src="/Content/images/loading.gif">', css: { border: 'none', background: 'transparent' } });

    if (!isTrue(valido)) {
        bootbox.alert("Ingrese un CE correcto!");
        $.unblockUI();
        js_exit();
    }

    return valido;
}