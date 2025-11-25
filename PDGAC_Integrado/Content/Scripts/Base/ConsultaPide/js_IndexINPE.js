$(function () {

});

function validaSearchFormINPE() {
    $("#div_InformacionINPE").html("");

    var valido = $("#INPE_APELLIDO_PATERNO").val() && $("#INPE_APELLIDO_MATERNO").val() && $("#INPE_NOMBRE").val();

    $.blockUI({ message: '<img src="/Content/images/loading.gif">', css: { border: 'none', background: 'transparent' } });

    if (!isTrue(valido)) {
        bootbox.alert("Ingrese todos los datos!");
        $.unblockUI();
        js_exit();
    }

    return valido;
}