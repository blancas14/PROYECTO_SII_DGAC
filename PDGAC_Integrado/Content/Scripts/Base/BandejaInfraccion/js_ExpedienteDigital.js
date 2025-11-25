$(document).ready(function () {
    $(window).load(function () {

        $("#XID_TIPO_ARCHIVO_JIAC").css("width", "100%").kendoComboBox({
            dataTextField: "text",
            dataValueField: "value",
            filter: "contains",
            change: function () {
                var cmb = this;
                if (cmb.selectedIndex < 0) {
                    cmb.value('');
                }
                else {

                    cargarGridExpediente(cmb.value());

                }
            }
        });

        cargarGridExpediente('');

        $("#addNewExpediente").click(function () {

            var url = $(this).attr('data-url');
            var divModal = $(this).attr('data-div');
            var divContenedor = $(this).attr('data-contenedor');

            var seccionModal = ".seccionModal";
            var seccionContenedor = ".contenedor";

            if (divModal) {
                seccionModal = "#" + divModal;
            }

            if (divContenedor) {
                seccionContenedor = "#" + divContenedor;
            }

            $.ajax({
                url: url,
                beforeSend: function () {
                    bloquoteObject();
                },
                success: function (data) {
                    desbloqObject();
                    $(seccionModal).html(data);
                    $(seccionContenedor).modal('show');
                }
            });
        });


        $("#gridExpedientes").on("click", ".k-grid-RptDownload", function (e) {
            e.preventDefault();
            var grid = $("#gridExpedientes").data("kendoGrid");
            var dataItem = grid.dataItem($(e.currentTarget).closest("tr"));
            window.open('/BandejaInfraccion/_DownloadDocumento?XID_ARCHIVO_DIGITAL_JIAC=' + dataItem.XID_ARCHIVO_DIGITAL_JIAC, '_blank');
        });


        $("#gridExpedientes").on("click", ".k-grid-RptRemove", function (e) {
            e.preventDefault();
            var grid = $("#gridExpedientes").data("kendoGrid");
            var dataItem = grid.dataItem($(e.currentTarget).closest("tr"));

            bootbox.confirm("¿Esta seguro que desea eliminar el Archivo: <b>" + dataItem.NOM_ARCHIVO + "</b>?", function (res) {
                if (res) {

                    $.ajax({
                        datatype: 'json',
                        contentType: "application/json",
                        url: '/BandejaInfraccion/_EliminarExpediente',
                        type: 'POST',
                        data: JSON.stringify({ XID_ARCHIVO_DIGITAL_JIAC: dataItem.XID_ARCHIVO_DIGITAL_JIAC }),
                        beforeSend: function () {
                            bloquoteObject();
                        },
                        success: function (data) {
                            console.log(data);
                            if (!data.rpta) {
                                errorAddModelo("divErrorLicencia", "ulListaErrorLicencia", data.errores);
                            } else {
                                $("#contenedor").modal('hide');
                                cargarGridExpediente($("#XID_TIPO_ARCHIVO_JIAC").data("kendoComboBox").value());
                            }

                            desbloqObject();

                        }
                    }).fail(function (jqxhr, textStatus, error) {
                        var err = textStatus + ', ' + error;
                        console.log("Request Failed: " + err);
                        desbloqObject();
                    });
                }
            });

        });

    });

    
});


function cargarGridExpediente(value) {

    $("#gridExpedientes").html('');

    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                type: "POST",
                url: "/BandejaInfraccion/ListarArchivosJIAC",
                contentType: "application/json",
                dataType: 'json'
            },
            parameterMap: function (options, operation) {
                return JSON.stringify({
                    XID_INFRACCION: $('#XID_INFRACCION').val(),
                    XID_TIPO_ARCHIVO_JIAC: value,
                    page: options.page,
                    pageSize: options.pageSize
                });
            }
        },
        schema: {
            data: "l_GEND_ARCHIVO_DIGITAL_JIAC",
            total: "pageSIze",
            type: 'json',
            model: {
                fields: {
                    ROW: { type: "string" },
                    XID_ARCHIVO_DIGITAL_JIAC: { type: "string" },
                    NOM_ARCHIVO: { type: "string" },
                    DESC_ARCHIVO_JIAC: { type: "string" },
                    STR_USUARIO_REG: { type: "string" },
                    FEC_REG: { type: "date" },
                    FLG_ESTADO: { type: "boolean" }

                }
            }
        },
        pageSize: 10,
        serverPaging: true,
        serverFiltering: true,
        serverSorting: true
    });

    var grid = $("#gridExpedientes").kendoGrid({

        dataSource: dataSource,
        scrollable: true,
        pageable: true,
        columns: [
            {
                field: "ROW",
                title: "N°",
                width: 50
            }, {
                field: "XID_ARCHIVO_DIGITAL_JIAC",
                title: "XID_ARCHIVO_DIGITAL_JIAC",
                hidden: true
            }, {
                field: "NOM_ARCHIVO",
                title: "NOMBRE",
                flex: 1
            }, {
                field: "DESC_ARCHIVO_JIAC",
                title: "T. ARCHIVO",
                width: 150
            }, {
                field: "STR_USUARIO_REG",
                title: "USUARIO",
                width: 120
            }, {
                field: "FEC_REG",
                title: "FECHA",
                format:"{0:MM-dd-yyyy HH:mm:ss}" ,
                width: 150
            }, {
                field: "FLG_ESTADO",
                title: "ACTIVO",
                width: 40,
                template: "# if (FLG_ESTADO == true) {# <input type='checkbox' checked='checked' disabled='disabled'/> # } else {# <input type='checkbox' disabled='disabled'/> #} #",
                width: 150
            }, {
                title: "<div align=center><strong>ACCIONES</strong></div>",
                template: "<div align=center> " +
                          "# if (FLG_ESTADO == true) {# <a class='btn btn-success btn-xs k-grid-RptDownload' data-toggle='tooltip' data-placement='bottom' title='Descargar Archivo'><span class='glyphicon glyphicon-download'></span></a># }# " +
                          "# if (FLG_ESTADO == true) {# <a class='btn btn-primary btn-xs k-grid-RptRemove' data-toggle='tooltip' data-placement='bottom' title='Eliminar Archivo'><span class='glyphicon glyphicon-trash'></span></a># }# " +
                          "</div>",
                width: 100
            }]
    }).data("kendoGrid");

}

function DownloadFile(e) {
    var dataItem = this.dataItem($(e.currentTarget).closest("tr"));
    console.log(dataItem.XID_ARCHIVO_DIGITAL_JIAC);

    //window.open('/BandejaInfraccion/_DownloadDocumento?XID_ARCHIVO_DIGITAL_JIAC=' + dataItem.XID_ARCHIVO_DIGITAL_JIAC, '_blank');

}

function EliminarFile(e) {

    var dataItem = this.dataItem($(e.currentTarget).closest("tr"));
    console.log(dataItem.XID_ARCHIVO_DIGITAL_JIAC);

    /*
    bootbox.confirm("¿Esta seguro que desea eliminar el Expediente?", function (res) {
        if (res) {

            $.ajax({
                datatype: 'json',
                contentType: "application/json",
                url: '/BandejaInfraccion/_EliminarExpediente',
                type: 'POST',
                data: JSON.stringify({ XID_ARCHIVO_DIGITAL_JIAC: dataItem.XID_ARCHIVO_DIGITAL_JIAC }),
                beforeSend: function () {
                    bloquoteObject();
                },
                success: function (data) {
                    console.log(data);
                    if (!data.rpta) {
                        errorAddModelo("divErrorLicencia", "ulListaErrorLicencia", data.errores);
                    } else {
                        $("#contenedor").modal('hide');
                        cargarGridExpediente();
                    }

                    desbloqObject();

                }
            }).fail(function (jqxhr, textStatus, error) {
                var err = textStatus + ', ' + error;
                console.log("Request Failed: " + err);
                desbloqObject();
            });
        }
    });
    */

}