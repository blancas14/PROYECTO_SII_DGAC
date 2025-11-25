$(function () {
    $("#XID_TRABAJADOR").css("width", "100%").kendoComboBox({
        dataTextField: "NOMBRE_COMPLETO",
        dataValueField: "XID_TRABAJADOR",
        filter: "contains",
        select: function (e) {
            if (e.item.index() <= 0) {
                $("#divTrabajador").hide();
                return;
            }
            var dataItem = this.dataItem(e.item.index());
            $.ajax({
                dataType: "json",
                url: "/Investigador/AjaxGetInfoTrabajador",
                data: {
                    XID_TRABAJADOR: dataItem.XID_TRABAJADOR
                },
                success: function (data) {
                    if (!data.Rpta) {
                        bootbox.alert('<h4 class="text-center">No se encuentra el trabajador</h4>');
                        $("#divTrabajador").hide();
                        desbloqObject();
                        return;
                    }

                    $("#divTrabajador").show();
                    $("#XID_TRABAJADOR").data("kendoComboBox").enable(false);

                    $("#NOMBRE_TRABAJADOR").html(data.Trabajador.NOMBRE_COMPLETO);
                    $("#DIRECCION_MTC").html(data.Trabajador.DIRECCION_MTC);
                    $("#COORDINACION_TECNICA").html(data.Trabajador.COORDINACION_TECNICA);
                    $("#CARGO").html(data.Trabajador.CARGO);

                    desbloqObject();
                }
            });
        }
    });

    $("#frmSaveInvestigador").submit(function (e) {
        e.preventDefault();

        var xid_investigador_ciaa = $("#XID_INVESTIGADOR_CIAA").val();
        var xid_trabajador = $("#XID_TRABAJADOR").val();
        var descripcion = $("#DESCRIPCION").val();
        var flg_estado = $("#FLG_ESTADO").is(":checked") == true ? true : false;
        var archivo_foto = $("#ARCHIVO_FOTO").val();
        var archivo_firma = $("#ARCHIVO_FIRMA").val();
        var file_archivo_foto = $("#FILE_ARCHIVO_FOTO").get(0);
        var file_archivo_firma = $("#FILE_ARCHIVO_FIRMA").get(0);
        
        var fileData = new FormData();
        fileData.append("XID_INVESTIGADOR_CIAA", xid_investigador_ciaa);
        fileData.append("DESCRIPCION", descripcion);
        fileData.append("FLG_ESTADO", flg_estado);
        fileData.append("ARCHIVO_FOTO", archivo_foto);
        fileData.append("ARCHIVO_FIRMA", archivo_firma);
        fileData.append("FILE_ARCHIVO_FOTO", file_archivo_foto.files[0]);
        fileData.append("FILE_ARCHIVO_FIRMA", file_archivo_firma.files[0]);

        if ($("#XID_TRABAJADOR").data('kendoComboBox').selectedIndex > 0)
            fileData.append("XID_TRABAJADOR", xid_trabajador);

        $.ajax({
            type: "POST",
            dataType: "json",
            url: "/Investigador/AjaxSaveInvestigador",
            data: fileData,
            contentType: false,
            processData: false,
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {
                if (!data.Rpta) {
                    desbloqObject();
                    errorAddModelo("divErrorInvestigador", "ulErrorInvestigador", data.Errors);
                    return;
                }

                buildGridInvestigador();

                $("#contenedor").modal("hide");

                desbloqObject();
            }
        });
    });

    $("#btnEditTrabajador").click(function (e) {
        $("#divTrabajador").hide();
        $("#XID_TRABAJADOR").data("kendoComboBox").value("");
        $("#XID_TRABAJADOR").data("kendoComboBox").enable();
    });
});

function previewImage(event, output_id) {
    var reader = new FileReader();
    reader.onload = function () {
        var output = document.getElementById(output_id);
        output.src = reader.result;
    }
    reader.readAsDataURL(event.target.files[0]);
}