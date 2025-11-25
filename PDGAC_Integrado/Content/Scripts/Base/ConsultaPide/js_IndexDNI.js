
function validaSearchFormReniec() {
    $("#div_InformacionRENIEC").html("");

    var valido = $("#NUMERO_DOCUMENTO").val() && $("#NUMERO_DOCUMENTO").val();

    $.blockUI({ message: '<img src="/Content/images/loading.gif">', css: { border: 'none', background: 'transparent' } });

    if (!isTrue(valido)) {
        bootbox.alert("Ingrese un DNI correcto!");
        $.unblockUI();
        js_exit();
    }

    return valido;
}