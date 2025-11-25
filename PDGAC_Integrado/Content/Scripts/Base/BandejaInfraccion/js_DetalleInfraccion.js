$(document).ready(function () {


    $("#txa_direcProcesal").attr("disabled", true);
    $("#SaveDireccion").attr("disabled", true);
});
$(function () {

});


$("#EditDireccion").click(function () {
    $("#txa_direcProcesal").removeAttr("disabled");
    $("#SaveDireccion").removeAttr("disabled");
    $("#txa_direcProcesal").focus();
});

$("#SaveDireccion").click(function () {
    $("#txa_direcProcesal").attr("disabled", true);
   

    bootbox.confirm("¿Estas de Actualizar la dereccion Procesal?", function (result) {
        if (result) {

            $.ajax({
                url: 'UpdateDirecProcesal',
                data: {
                    xid_expediente: $("#XID_INFRACCION").val()
                    , direc_procesal: $("#txa_direcProcesal").val()
                },
                success: function (data) {
                    console.log(data);
                    if (!data.rpta) {
                        bootbox.alert(data.errores);
                    } else {
                        bootbox.alert(data.errores);
                        $("#contenedor").modal('hide');
                    }
                }
            });
        }
    });

});

$("#btnExportar").click(function () {

    var nom_archivo = $("#XDESC_DOC_TRAMITE").val() + '.pdf';

    kendo.drawing.drawDOM($('#div_general')[0])
                        .then(function (group) {
                            return kendo.drawing.exportPDF(group, {
                                PaperKind: 'A4',
                                margin: {
                                    left: '1cm',
                                    top: '1cm',
                                    right: '1cm',
                                    bottom: '1cm'
                                }
                            });
                        })
                        .done(function (data) {
                            kendo.saveAs({
                                dataURI: data,
                                fileName: nom_archivo
                            });
                        });


});

$("#btnPrint").click(function () {
    var _xidinfraccion = $("#XID_INFRACCION").val();

    $.ajax({
        url: "/BandejaInfraccion/PrintInfraccion?XID_INFRACCION=" + _xidinfraccion,
        beforeSend: function () {
            bloquoteObject();
        },
        success: function (data) {
            desbloqObject();
            $(".seccionModal").html(data);
            $(".contenedor").modal('show');
        }
    });


});