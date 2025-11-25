$(document).ready(function () {
    
    gridFileIDS();

    $("#btnAgregarFile").bind("click", function () {
        if (ValidaDatos()) {

            var url = $(this).attr("data-url");

            var seccionModal = ".seccionModal2";
            var seccionContenedor = ".contenedor2";


            $.ajax({
                url: url,
                beforeSend: function () {
                    bloquoteObject();
                    bloquoteModal();
                },
                success: function (data) {
                    desbloqObject();
                    desbloqModal();
                    $(seccionModal).html(data);
                    $(seccionContenedor).modal('show');
                },
                error: function (xhr, ajaxOptions, thrownError) {
                    desbloqObject();
                    console.log(xhr.status);
                    console.log(xhr.responseText);
                    console.log(thrownError);
                }
            });

        }
        


    });

    $("#btnEliminarFile").bind("click", function () {
        var url = $(this).attr("data-url");
        var gridData = $("#gridFilesIDS").data("kendoGrid");
        var itemData = gridData.dataItem(gridData.select());
        
        if (itemData != null) {
            $.ajax({
                type: "POST",
                datatype: 'json',
                url: url,
                data: JSON.stringify({ Index: itemData.XID_ARCHIVO_IDS }),
                contentType: "application/json",
                beforeSend: function () {
                    bloquoteObject();
                    bloquoteModal();
                },
                success: function (data) {
                    desbloqModal();
                    if (!data.rpta) {
                        errorAddModelo("divErrorExpediente", "ulListaExpediente", data.errores);
                        desbloqObject();
                    } else {
                        $('#gridFilesIDS').data('kendoGrid').dataSource.read();
                        $('#gridFilesIDS').data('kendoGrid').refresh();
                    }
                    desbloqObject();
                }
            }).fail(function (jqxhr, textStatus, error) {
                var err = textStatus + ', ' + error;
                desbloqObject();
            });
        }
        else {
            bootbox.alert("Seleccione un registro!");
            //$('#error').removeClass("hidden");
        }
    });

    $("#btnDescargarFile").bind("click", function () {
        var url = $(this).attr("data-url");
        var gridData = $("#gridFilesIDS").data("kendoGrid");
        var itemData = gridData.dataItem(gridData.select());

        if (itemData != null) {
            var strRuta = "/ConsultaAeronaveIDS/DownloadDocumento?"
            strRuta += "Index=" + itemData.XID_ARCHIVO_IDS;
            console.log(strRuta);
            window.open(strRuta);
        }
        else {
            bootbox.alert("Seleccione un registro!");
        }
    });

    $("#btnRegistroExpediente").bind("click", function () {
        
        if(ValidaDatos()){

            var T_GENM_AERONAVE_IDS = {
                XID_AERONAVE_IDS: $("#XID_AERONAVE_IDS").val().trim(),
                NUMERO_EXPEDIENTE: $("#NUMERO_EXPEDIENTE").val().trim()
            }

                $.ajax({
                    type: "POST",
                    datatype: 'json',
                    url: '/ConsultaAeronaveIDS/UpdateExpediente',
                    data: JSON.stringify({ objAeronaveIDS: T_GENM_AERONAVE_IDS }),
                    contentType: "application/json",
                    beforeSend: function () {
                        bloquoteObject();               
                    },
                    success: function (data) {
                
                        if (!data.rpta) {
                            errorAddModelo("divErrorExpediente", "ulListaExpediente", data.errores);
                            desbloqObject();
                        } else {
                            $("#contenedor").modal("hide");
                            $('#gridBandejaAeronave').data('kendoGrid').dataSource.read();
                            $('#gridBandejaAeronave').data('kendoGrid').refresh();
                        }
                        desbloqObject();
                    }
                }).fail(function (jqxhr, textStatus, error) {
                    var err = textStatus + ', ' + error;
                    desbloqObject();
                });
        }
        
        
    });

});

function gridFileIDS() {
    $("#gridFilesIDS").html('');

    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                type: "POST",
                url: "/ConsultaAeronaveIDS/ListaArchivos",
                contentType: "application/json",
                dataType: 'json'
            },
            parameterMap: function (options, operation) {
                return JSON.stringify({ Index: $('#XID_AERONAVE_IDS').val() });
            }
        },
        schema: {
            data: "lista",
            type: 'json',
            model: {
                fields: {
                    XID_ARCHIVO_IDS: { type: "string" },
                    ARCHIVO: { type: "string" }
                }
            }
        }
    });

    var grid = $("#gridFilesIDS").kendoGrid({
        dataSource: dataSource,
        scrollable: true,
        selectable: "row",
        columns: [
            {
                field: "XID_ARCHIVO_IDS",
                width: 90,
                title: "XID_ARCHIVO_IDS",
                hidden: true
            }, {
                field: "ARCHIVO",
                flex: 1,
                title: "NOMBRE"
            }]
    }).data("kendoGrid");

}

function ValidaDatos() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if ($("#NUMERO_EXPEDIENTE").val().trim() == "") {
        flg = false;
        objData.push({ "NUMERO_EXPEDIENTE": [{ ErrorMessage: "Debe ingresar el nùmero de expediente" }] })
    }


    if (flg) {
        $("#divErrorExpediente").hide();
    }
    else {
        $("#divErrorExpediente").html('<strong>No se puede grabar</strong><ul id="ulListaExpediente"></ul>');
        errorAddJS("divErrorExpediente", "ulListaExpediente", objData)
    }

    return flg;
}