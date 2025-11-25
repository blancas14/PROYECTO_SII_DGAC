$(function () {

   
});

function validaSearchFormSUNAT() {
    $("#div_InformacionSUNATRS").html("");

    var valido = $("#SUNAT_RAZON_SOCIAL").val() && $("#SUNAT_RAZON_SOCIAL").val();

    $.blockUI({ message: '<img src="/Content/images/loading.gif">', css: { border: 'none', background: 'transparent' } });

    if (!isTrue(valido)) {
        bootbox.alert("Ingrese una Razón Social correctaa!");
        $.unblockUI();
        js_exit();
    }

    return valido;
}

function validaSearchFormRUC() {
    $("#div_InformacionRUC").html("");

    var valido = $("#TXT_NUMERO_RUC").val() && $("#TXT_NUMERO_RUC").val();

    $.blockUI({ message: '<img src="/Content/images/loading.gif">', css: { border: 'none', background: 'transparent' } });

    if (!isTrue(valido)) {
        bootbox.alert("Ingrese una RUC correcto!");
        $.unblockUI();
        js_exit();
    }

    return valido;
}