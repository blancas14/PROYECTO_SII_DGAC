$(document).ready(function () {
    //archivo
    $(window).load(function () {

        cargarGridExpediente();
        

        $(".comboBox").css("width", "100%").kendoComboBox();


        $("#grid").kendoGrid({
            detailTemplate: kendo.template($("#template").html()),
            detailInit: detailInit,
            dataBound: function () {
                this.expandRow(this.tbody.find("tr.k-master-row").first());
            }
        });

        

        $("#addNewExpediente").click(function () {

            //console.log("COn tabla");
            var dataDetalleLicencias = $("#gridLicencias").data("kendoGrid");
            var itemDataLicencias = dataDetalleLicencias.dataItem(dataDetalleLicencias.select());

            if (itemDataLicencias != undefined) {

            var url = $(this).attr('data-url') + '?Id_Personal_Aeronautico=' + $('#XID_PERSONAL_AERONAUTICO').val() + '&Id_Licencia=' + itemDataLicencias.XID_LICENCIA;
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

            }
            else {
                bootbox.alert("Seleccione un registro de la tabla");
            }

        });

        
               

    });

    
});


function cargarGridExpediente() {
    $("#gridLicencias").html('');

    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                type: "POST",
                url: "/Expediente/ListarLicencia",
                contentType: "application/json",
                dataType: 'json'
            },
            parameterMap: function (options, operation) {
                return JSON.stringify({ objId_Personal_Aeronautico: $('#XID_PERSONAL_AERONAUTICO').val() });
            }
        },
        schema: {
            data: "l_GENM_LICENCIA",
            total: "pageSize",
            type: 'json',
            model: {
                fields: {
                    XID_LICENCIA: { type: "string" },
                    NRO_LICENCIA: { type: "string" },
                    TIPO_LICENCIA: { type: "string" },
                    FLG_ESTADO: { type: "boolean" }


                }
            }
        },
        serverFiltering: true,
        serverSorting: true
    });

    var grid = $("#gridLicencias").kendoGrid({

        dataSource: dataSource,
        scrollable: true,
        detailTemplate: kendo.template($("#template").html()),
        detailInit: detailInit,
        selectable: "multiple",
        dataBound: function () {
            this.expandRow(this.tbody.find("tr.k-master-row").first());
        },
        //height: 400,
        columns: [
            {
                field: "XID_LICENCIA",
                title: "XID_LICENCIA",
                hidden: true
            }, {
                field: "NRO_LICENCIA",
                title: "<div align=center>NRO. LICENCIA</div>",
                template: "# if (FLG_SUSPENCION == true) {# <div align=center style='color:red' >#: NRO_LICENCIA #</div> # } else {# <div align=center>#: NRO_LICENCIA #</div> #}  #",
                width: 100
            }, {
                field: "TIPO_LICENCIA",
                title: "<div align=center>TIPO LICENCIA</div>",
                template: "# if (FLG_SUSPENCION == true) {# <div align=center style='color:red' >#: TIPO_LICENCIA #</div> # } else {# <div align=center >#: TIPO_LICENCIA #</div> #}  #",
                width: 400
            }]
    }).data("kendoGrid");

}


function detailInit(e) {
    var datoComboBox = "0";

    var dataSourceTipoExpediente = new kendo.data.DataSource({
        transport: {
            read: {
                type: "POST",
                url: "/Expediente/ListarTipoExpediente",
                contentType: "application/json",
                dataType: 'json'
            },
            parameterMap: function (options, operation) {
                return JSON.stringify({ objId_Licencia: e.data.XID_LICENCIA });
            }
        },
        schema: {
            data: "l_GENM_TIPO_EXPEDIENTE_LIC",
            total: "pageSize",
            type: 'json'
        },
        serverFiltering: true,
        serverSorting: true
    });

    var dataSourceExpediente = new kendo.data.DataSource({
        transport: {
            read: {
                type: "POST",
                url: "/Expediente/ListarExpediente",
                contentType: "application/json",
                dataType: 'json'
            },
            parameterMap: function (options, operation) {
                return JSON.stringify({ objId_Licencia: e.data.XID_LICENCIA, objId_Tipo_Expediente: datoComboBox, page: options.page, pageSize: options.pageSize });
            }
        },
        schema: {
            data: "l_GENM_EXPEDIENTE_LICENCIA",
            total: "pageSize",
            type: 'json',
            model: {
                fields: {
                    XID_EXPEDIENTE_LICENCIA: { type: "string" },
                    XID_PERSONAL_AERONAUTICO: { type: "string" },
                    NRO_LEGAJO: { type: "string" },
                    XID_LICENCIA: { type: "string" },
                    RUTA: { type: "string" },
                    NOMBRE_ARCHIVO: { type: "string" },
                    XID_TIPO_EXPEDIENTE_LIC: { type: "string" }


                }
            }
        },
        pageSize: 10,
        serverPaging: true,
        serverFiltering: true,
        serverSorting: true
    });
    

    var detailRow = e.detailRow

    detailRow.find(".tabstrip").kendoTabStrip();

    var grid =  detailRow.find(".EXPEDIENTE").kendoGrid({

        dataSource: dataSourceExpediente,
        toolbar: kendo.template($("#templateComboBox").html()),
        //height: 200,
        sortable: true,
        pageable: true,
        columns: [
            {
                field: "XID_EXPEDIENTE_LICENCIA",
                title: "XID_EXPEDIENTE_LICENCIA",
                hidden: true
            }, {
                field: "XID_PERSONAL_AERONAUTICO",
                title: "XID_PERSONAL_AERONAUTICO",
                hidden: true
            }, {
                field: "RUTA",
                title: "RUTA",
                hidden: true
            }, {
                field: "NRO_LEGAJO",
                title: "NRO. LEGAJO",
                width: 80
            }, {
                field: "NOMBRE_ARCHIVO",
                title: "NOMBRE ARCHIVO",
                width: 240
            }, {
                field: "TIPO_EXPEDIENTE",
                title: "TIPO EXPEDIENTE",
                width: 120
            }, {
                field: "LOGIN",
                title: "USUARIO",
                width: 100
            }, {
                command: [
                    {
                        name: "edit",
                        text: " ",
                        template: "<div align=center><a class='btn btn-primary btn-xs k-button-icontext k-grid-edit' data-toggle='tooltip' data-placement='bottom' title='Descargar Expediente' ><span class='glyphicon glyphicon-download'></span></a>",
                        click: DownloadFile
                    },{
                        name: "info",
                        text: " ",
                        template: "<a style='margin-left:3px;' class='btn btn-primary btn-xs  k-grid-info' data-toggle='tooltip' data-placement='bottom' title='Eliminar Expediente'><span class='glyphicon glyphicon-trash'></span></a> </div>",
                        click: EliminarFile
                    }],
                title: "<div align=center>ACCIONES</div>",
                width: "40px"
            }
        ]



    });

    console.log(grid);
    console.log(dataSourceTipoExpediente);


    detailRow.find("#TipoExpediente").css({ "width": "40%", "height": "auto" }).kendoDropDownList({
        dataTextField: "DESCRIPCION",
        dataValueField: "XID_TIPO_EXPEDIENTE_LIC",
        autoBind: false,
        optionLabel: "Seleccione",
        //dataSource: {
        //    type: "odata",
        //    severFiltering: true,
        //    transport: {
        //        read: "//demos.telerik.com/kendo-ui/service/Northwind.svc/Categories"
        //    }
        //},
        dataSource: dataSourceTipoExpediente,
        change: function () {
            var value = this.value();
            datoComboBox = value;
            grid.data("kendoGrid").dataSource.read()
        }
    });

    console.log(detailRow);
    
}


function DownloadFile(e) {
    var dataItem = this.dataItem($(e.currentTarget).closest("tr"));
     
    window.open('/Expediente/DownloadDocumento?XID_EXPEDIENTE_LICENCIA=' + dataItem.XID_EXPEDIENTE_LICENCIA, '_blank');

}

function EliminarFile(e) {

    var dataItem = this.dataItem($(e.currentTarget).closest("tr"));

    bootbox.confirm("<b>¿Esta seguro que desea eliminar el Expediente?. </b>", function (res) {
        if (res) {

            $.ajax({
                datatype: 'json',
                contentType: "application/json",
                url: '/Expediente/EliminarExpediente',
                type: 'POST',
                data: JSON.stringify({ Id_Expediente: dataItem.XID_EXPEDIENTE_LICENCIA }),
                beforeSend: function () {
                    bloquoteObject();
                },
                success: function (data) {
                    console.log(data);
                    if (!data.rpta) {
                        errorAddModelo("divErrorLicencia", "ulListaErrorLicencia", data.errores);
                    } else {
                        $("#contenedor").modal('hide');
                        $("body").find(".EXPEDIENTE").data('kendoGrid').dataSource.read();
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

}