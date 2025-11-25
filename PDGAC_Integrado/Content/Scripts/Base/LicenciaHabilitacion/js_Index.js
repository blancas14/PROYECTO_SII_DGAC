$(document).ready(function () {
    $(window).load(function () {

        cargarGridLicencia();
        cargarGridVinculoLaboral();

        $("#btnUltimoNroLic").click(function () {
            var url = '/LicenciaHabilitacion/UltimoNumeroLicencia';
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

         $("#addNewLicencia").click(function () {

            var url = $(this).attr('data-url') + '?Id_Personal_Aeronautico=' + $('#XID_PERSONAL_AERONAUTICO').val();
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


        $("#gridLicencias").on("click", ".k-grid-EditarLicencia", function (e) {
            e.preventDefault();
            var grid = $("#gridLicencias").data("kendoGrid");
            var dataItem = grid.dataItem($(e.currentTarget).closest("tr"));
            console.log(dataItem);

            var url = '/LicenciaHabilitacion/EditarLicencia?Index=' + dataItem.XID_LICENCIA + '&Id_Personal_Aeronautico=' + dataItem.XID_PERSONAL_AERONAUTICO;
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

                    if (data.rpta == "1") {
                        bootbox.alert("No se han registrado todos los datos");
                        desbloqObject();
                    } else {
                        desbloqObject();
                        $(seccionModal).html(data);
                        $(seccionContenedor).modal('show');
                    }
                }
            });
        });

        
        $("#gridLicencias").on("click", ".k-grid-RegistroHabilitacion", function (e) {
            e.preventDefault();
            var grid = $("#gridLicencias").data("kendoGrid");
            var dataItem = grid.dataItem($(e.currentTarget).closest("tr"));
            console.log(dataItem);

            var url = '/LicenciaHabilitacion/EditarHabilitacion?Id_Tipo_Licencia=' + dataItem.XID_TIPO_LICENCIA + '&Id_Licencia=' + dataItem.XID_LICENCIA;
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

                    if (data.rpta == "1") {
                        bootbox.alert("No se han registrado todos los datos");
                        desbloqObject();
                    } else {
                        desbloqObject();
                        $(seccionModal).html(data);
                        $(seccionContenedor).modal('show');
                    }
                }
            });
        });
        /*
        $("#gridLicencias").on("click", ".k-grid-EditarHabilitacion", function (e) {
            e.preventDefault();
            //kendo.template($("#template").html()),

            //var grid = $("#gridLicencias").find("div.gridDetAsociadas").data("kendoGrid")
            var grid = $("#gridLicencias").data("kendoGrid");
            var dataItem = grid.dataItem($(e.currentTarget).closest("tr"));

            //console.log("dataItem");
            console.log(dataItem);

            var url = '/LicenciaHabilitacion/EditarHabilitacion?Id_Tipo_Licencia=' + dataItem.XID_TIPO_LICENCIA + '&Index=' + dataItem.TIPO_HABILITACION  + '&Id_Licencia=' + dataItem.XID_LICENCIA;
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

                    if (data.rpta == "1") {
                        bootbox.alert("No se han registrado todos los datos");
                        desbloqObject();
                    } else {
                        desbloqObject();
                        $(seccionModal).html(data);
                        $(seccionContenedor).modal('show');
                    }
                }
            });
        });
        */
        $("#gridLicencias").on("click", ".k-grid-RegistroEvaluacion", function (e) {
            e.preventDefault();
            var grid = $("#gridLicencias").data("kendoGrid");
            var dataItem = grid.dataItem($(e.currentTarget).closest("tr"));
            console.log(dataItem);

            var url = '/LicenciaHabilitacion/EditarEvaluacion?Id_Tipo_Licencia=' + dataItem.XID_TIPO_LICENCIA + '&Id_Licencia=' + dataItem.XID_LICENCIA;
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

                    if (data.rpta == "1") {
                        bootbox.alert("No se han registrado todos los datos");
                        desbloqObject();
                    } else {
                        desbloqObject();
                        $(seccionModal).html(data);
                        $(seccionContenedor).modal('show');
                    }
                }
            });
        });

        $("#gridLicencias").on("click", ".k-grid-EvaluacionMedica", function (e) {
            e.preventDefault();
            var grid = $("#gridLicencias").data("kendoGrid");
            var dataItem = grid.dataItem($(e.currentTarget).closest("tr"));
            console.log(dataItem.XID_LICENCIA);
            console.log(dataItem.XID_PERSONAL_AERONAUTICO);
            console.log(dataItem.XID_TIPO_LICENCIA);
                        
            var url = '/AsociarEvalMedica/AsociarEvalMedica?Id_Licencia=' + dataItem.XID_LICENCIA + '&Id_Personal_Aeronautico=' + dataItem.XID_PERSONAL_AERONAUTICO + '&Id_Tipo_Licencia=' + dataItem.XID_TIPO_LICENCIA;            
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

        $("#gridLicencias").on("click", ".k-grid-EvaluacionMedicaPandemia", function (e) {
            e.preventDefault();
            var grid = $("#gridLicencias").data("kendoGrid");
            var dataItem = grid.dataItem($(e.currentTarget).closest("tr"));
            console.log(dataItem.XID_LICENCIA);
            console.log(dataItem.XID_PERSONAL_AERONAUTICO);
            console.log(dataItem.XID_TIPO_LICENCIA);

            var url = '/AsociarEvalMedica/AsociarEvalPandemia?Id_Licencia=' + dataItem.XID_LICENCIA + '&Id_Personal_Aeronautico=' + dataItem.XID_PERSONAL_AERONAUTICO + '&Id_Tipo_Licencia=' + dataItem.XID_TIPO_LICENCIA;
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

        $("#gridLicencias").on("click", ".k-grid-RptCertificadoLic", function (e) {
            e.preventDefault();
            var grid = $("#gridLicencias").data("kendoGrid");
            var dataItem = grid.dataItem($(e.currentTarget).closest("tr"));
            console.log(dataItem.XID_LICENCIA);
            console.log(dataItem.XID_PERSONAL_AERONAUTICO);
            console.log(dataItem.XID_TIPO_LICENCIA);

            var url = '/PersonalAeronautico/ConstanciaLicencia?Id_Licencia=' + dataItem.XID_LICENCIA + '&Id_Personal_Aeronautico=' + dataItem.XID_PERSONAL_AERONAUTICO;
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

        $("#gridLicencias").on("click", ".k-grid-RegistroHorasVuelo", function (e) {
            e.preventDefault();
            var grid = $("#gridLicencias").data("kendoGrid");
            var dataItem = grid.dataItem($(e.currentTarget).closest("tr"));
            console.log(dataItem.XID_LICENCIA);

            var url = '/HorasVuelo/MuestraHora?Id_Licencia=' + dataItem.XID_LICENCIA + '&Id_Personal_Aeronautico=' + dataItem.XID_PERSONAL_AERONAUTICO + '&Id_Tipo_Licencia=' + dataItem.XID_TIPO_LICENCIA;
            
            window.location.href = url;
            /*var divModal = $(this).attr('data-div');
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
            });*/

        });

        $("#gridLicencias").on("click", ".k-grid-Rptlicencia", function (e) {
            e.preventDefault();
            var grid = $("#gridLicencias").data("kendoGrid");
            var dataItem = grid.dataItem($(e.currentTarget).closest("tr"));
            console.log(dataItem.XID_LICENCIA);
           
            modalAjaxReporte("/LicenciaHabilitacion/VerRptLicenciaCard", { XID_LICENCIA: dataItem.XID_LICENCIA, ID_EMISION_CARD: dataItem.ID_EMISION_CARD });
        });

        
              
        $("#gridLicencias").on("click", ".k-grid-EliminarLicencia", function (e) {
            e.preventDefault();
            var grid = $("#gridLicencias").data("kendoGrid");
            var dataItem = grid.dataItem($(e.currentTarget).closest("tr"));

            bootbox.confirm("<b>¿Esta seguro que desea eliminar la licencia?. ¡Este procedimiento es irreversible!.</b>", function (res) {
                if (res) {

                    $.ajax({
                        datatype: 'json',
                        contentType: "application/json",
                        url: '/LicenciaHabilitacion/EliminarLicencia',
                        type: 'POST',
                        data: JSON.stringify({ Id_Licencia: dataItem.XID_LICENCIA }),
                        beforeSend: function () {
                            bloquoteObject();
                        },
                        success: function (data) {
                            console.log(data);
                            if (!data.rpta) {
                                errorAddModelo("divErrorLicencia", "ulListaErrorLicencia", data.errores);
                            } else {
                                $("#contenedor").modal('hide');
                                errores = lista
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


//TABLA
function cargarGridLicencia() {
    $("#gridLicencias").html('');

    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                type: "POST",
                url: "/LicenciaHabilitacion/ListarLicencia",
                contentType: "application/json",
                dataType: 'json'
            },
            parameterMap: function (options, operation) {
                return JSON.stringify({ objId_Personal_Aeronautico: $('#XID_PERSONAL_AERONAUTICO').val()});
            }
        },
        schema: {
            data: "l_GENM_LICENCIA",
            total: "pageSize",
            type: 'json',
            model: {
                fields: {
                    XID_LICENCIA: { type: "string" },
                    XID_PERSONAL_AERONAUTICO: { type: "string" },
                    NRO_LICENCIA: { type: "string" },
                    XID_TIPO_LICENCIA: { type: "string" },
                    TIPO_LICENCIA: { type: "string" },
                    XFECHA_EXPEDICION: { type: "string" },
                    FLG_ESTADO: { type: "boolean" },
                    FLG_SUSPENCION: { type: "boolean" },
                    FLG_VENCIMIENTO_APTOMEDICO: { type: "boolean" },
                    FLG_ACU_HORA: { type: "boolean" },
                    XFECHA_SUSPENCION: { type: "string" },
                    MOTIVO_SUSPENCION: { type: "string" }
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
                field: "XID_PERSONAL_AERONAUTICO",
                title: "XID_PERSONAL_AERONAUTICO",
                hidden: true
            }, {
                field: "XID_TIPO_LICENCIA",
                title: "XID_TIPO_LICENCIA",
                hidden: true
            }, {
                field: "FLG_HISTORICO",
                title: "FLG_HISTORICO",
                hidden: true
            }, {
                field: "FLG_VENCIMIENTO_APTOMEDICO",
                title: "FLG_VENCIMIENTO_APTOMEDICO",
                hidden: true
            }, {
                field: "FLG_ACU_HORA",
                title: "FLG_ACU_HORA",
                hidden: true
            }, {
                field: "ID_EMISION_CARD",
                title: "ID_EMISION_CARD",
                hidden: true
            }, {
                field: "NRO_LICENCIA",
                title: "<div align=center>NRO. LICENCIA</div>",
                template: "# if (FLG_SUSPENCION == true) {# <div align=center style='color:red' >#: NRO_LICENCIA #</div> # } else {# <div align=center>#: NRO_LICENCIA #</div> #}  #",
                width: 50
            }, {
                field: "TIPO_LICENCIA",
                title: "<div align=center>TIPO LICENCIA</div>",
                template: "# if (FLG_SUSPENCION == true) {# <div align=center style='color:red' >#: TIPO_LICENCIA #</div> # } else {# <div align=center >#: TIPO_LICENCIA #</div> #}  #",
                width: 160
            }, {
                field: "XFECHA_EXPEDICION",
                title: "<div align=center>FECHA EXPEDICION</div>",
                template: "# if (FLG_SUSPENCION == true) {# <div align=center style='color:red' >#: XFECHA_EXPEDICION #</div> # } else {# <div align=center >#: XFECHA_EXPEDICION #</div> #}  #",
                width: 100
            }, {
                field: "FLG_SUSPENCION",
                title: "<div align=center>SUSPENDIDO</div>",
                template: "# if (FLG_SUSPENCION == true) {# <div align=center> <input type='checkbox' checked='checked' disabled='disabled'/> </div> # } else {# <div align=center> <input type='checkbox' disabled='disabled'/></div> #} #",
                width: 50
            },{
                title: "<div align=center>ACCIONES</div>",
                template: " # if (FLG_HISTORICO == false) {#  <div align=center> " +
                          "<a class='btn btn-primary btn-xs k-grid-EditarLicencia' data-toggle='tooltip' data-placement='bottom' title='Editar Licencia'><span class='glyphicon glyphicon-edit'></span></a> " +
                          "# if (FLG_SUSPENCION == false) {# <a class='btn btn-primary btn-xs k-grid-RegistroEvaluacion' data-toggle='tooltip' data-placement='bottom' title='Registro de Evaluación'><span class='glyphicon glyphicon-hourglass'></span></a> #} #" +
                          "# if (FLG_SUSPENCION == false) {# <a class='btn btn-primary btn-xs k-grid-RegistroHabilitacion' data-toggle='tooltip' data-placement=bottom title='Registro de Habilitacion'><span class='glyphicon glyphicon-star'></span></a>  #} #" +
                          " # if (FLG_ACU_HORA == true) {#  <a class='btn btn-primary btn-xs k-grid-RegistroHorasVuelo' data-toggle='tooltip' data-placement=bottom title='Registro de horas de vuelo'><span class='glyphicon glyphicon-time'></span></a> #} #" +
                          "<a class='btn btn-primary btn-xs k-grid-RptCertificadoLic' data-toggle='tooltip' data-placement='bottom' title='Certificado Licencia'><i class='fa fa-lightbulb-o'></i></a> " +
                          " # if (FLG_VENCIMIENTO_APTOMEDICO == true) {#  <a class='btn btn-primary btn-xs k-grid-EvaluacionMedica' data-toggle='tooltip' data-placement='bottom' title='Asociar Evaluacion Médica'><i class='fa fa-paperclip'></i></a> <a class='btn btn-success btn-xs k-grid-EvaluacionMedicaPandemia' data-toggle='tooltip' data-placement='bottom' title='Asociar Evaluacion Médica Por Pandemia'><i class='fa fa-paperclip'></i></a> #} #" +
                          "<a class='btn btn-primary btn-xs k-grid-Rptlicencia' data-toggle='tooltip' data-placement='bottom' title='Reporte Licencia Card'><i class='fa fa-file-pdf-o'></i></a> " +                          
                          "<a class='btn btn-primary btn-xs k-grid-EliminarLicencia' data-toggle='tooltip' data-placement='bottom' title='Eliminar Licencia'><span class='glyphicon glyphicon-trash'></span></a> " +
                          "</div> # } else {# <div align=center>  <b>LICENCIA HISTORICA</b> </br> <a class='btn btn-primary btn-xs k-grid-EditarLicencia' data-toggle='tooltip' data-placement='bottom' title='Editar Licencia'><span class='glyphicon glyphicon-edit'></span></a> </div> #} #",
                width: 80
            }]
    }).data("kendoGrid");

}


function detailInit(e) {

    var dataSourceHabilitacion = new kendo.data.DataSource({
        transport: {
            read: {
                type: "POST",
                url: "/LicenciaHabilitacion/ListarHabilitacion",
                contentType: "application/json",
                dataType: 'json'
            },
            parameterMap: function (options, operation) {
                return JSON.stringify({ objId_Licencia: e.data.XID_LICENCIA });
            }
        },
        schema: {
            data: "l_GENM_HABILITACION_LIC",
            total: "pageSize",
            type: 'json',
            model: {
                fields: {
                    XID_HABILITACION_LIC: { type: "string" },
                    XID_LICENCIA: { type: "string" },
                    XID_TIPO_HABILITACION_LIC: { type: "string" },
                    XID_TIPO_LICENCIA: { type: "string" },
                    TIPO_HABILITACION: { type: "string" },
                    XFECHA_EXPEDICION: { type: "string" },
                    FLG_ESTADO: { type: "boolean" },
                    XFECHA_SUSPENCION: { type: "string" },
                    MOTIVO_SUSPENCION: { type: "string" }

                }
            }
        },
        serverFiltering: true,
        serverSorting: true
    });



    var dataSourceEvaluacion = new kendo.data.DataSource({
        transport: {
            read: {
                type: "POST",
                url: "/LicenciaHabilitacion/ListarEvaluacion",
                contentType: "application/json",
                dataType: 'json'
            },
            parameterMap: function (options, operation) {
                return JSON.stringify({ objId_Licencia: e.data.XID_LICENCIA });
            }
        },
        schema: {
            data: "l_GENM_EVALUACION_LIC",
            total: "pageSize",
            type: 'json',
            model: {
                fields: {
                    XID_EVALUACION_LIC: { type: "string" },
                    ID_EVALUACION_LIC: { type: "int" },
                    XID_LICENCIA: { type: "string" },
                    XID_TIPO_EVALUACION_LIC: { type: "string" },
                    XID_TIPO_LICENCIA: { type: "string" },
                    TIPO_EVALUACION: { type: "string" },
                    XFECHA_EXPEDICION: { type: "string" },
                    XFECHA_VENCIMIENTO: { type: "string" },
                    XFECHA_PRORROGA: { type: "string" },
                    NUMERO_CERTIFICADO: { type: "int" },
                    FLG_ESTADO: { type: "boolean" },
                    FLG_SUSPENCION: { type: "boolean" },
                    FLG_CERTIFICADO: { type: "boolean" },
                    FLG_BTN_ACTIVO: { type: "boolean" }


                }
            }
        },
        serverFiltering: true,
        serverSorting: true
    });


    var detailRow = e.detailRow;
    detailRow.find(".tabstrip").kendoTabStrip({
        animation: {
            open: { effects: "fadeIn" }
        }
    });

    detailRow.find(".Habilitacion").kendoGrid({

        dataSource: dataSourceHabilitacion,
        scrollable: false,
        sortable: true,
        detailTemplate: kendo.template($("#templateHabilitacion").html()),
        detailInit: detailInitHabilitacion,
        dataBound: function () {
            this.expandRow(this.tbody.find("tr.k-master-row").first());
        },
        columns: [
            {
                field: "XID_HABILITACION_LIC",
                title: "XID_HABILITACION_LIC",
                hidden: true
            }, {
                field: "XID_LICENCIA",
                title: "XID_LICENCIA",
                hidden: true
            }, {
                field: "XID_TIPO_HABILITACION_LIC",
                title: "XID_TIPO_HABILITACION_LIC",
                hidden: true
            }, {
                field: "XID_TIPO_LICENCIA",
                title: "XID_TIPO_LICENCIA",
                hidden: true
            }, {
                field: "NRO_ORDEN",
                title: "NRO_ORDEN",
                hidden: true
            }, {
                field: "XNRO_ORDEN",
                title: "<div align=center>NRO. ORDEN</div>",
                template: "# if (FLG_SUSPENCION == true) {# <div align=center style='color:red' >#: XNRO_ORDEN #</div> # } else {# <div align=center>#: XNRO_ORDEN #</div> #}  #",
                width: 40
            }, {
                field: "TIPO_HABILITACION",
                title: "<div align=center>TIPO HABILITACION</div>",
                template: "# if (FLG_SUSPENCION == true) {# <div align=center style='color:red' >#: TIPO_HABILITACION #</div> # } else {# <div align=center>#: TIPO_HABILITACION #</div> #}  #",
                width: 150
            },{
                field: "XFECHA_EXPEDICION",
                title: "<div align=center>FECHA EXPEDICION</div>",
                template: "# if (FLG_SUSPENCION == true) {# <div align=center style='color:red' >#: XFECHA_EXPEDICION #</div> # } else {# <div align=center>#: XFECHA_EXPEDICION #</div> #}  #",
                width: 100
            },{
                field: "FLG_SUSPENCION",
                title: "<div align=center>SUSPENDIDO</div>",
                template: "# if (FLG_SUSPENCION == true) {# <div align=center> <input type='checkbox' checked='checked' disabled='disabled'/> </div> # } else {# <div align=center> <input type='checkbox' disabled='disabled'/></div> #} #",
                width: 60
            }, {
                template: "<div align=center>" +
                          "<a class='btn btn-primary btn-xs k-grid-EditarHabilitacion' data-toggle='tooltip' data-placement='bottom' title='Editar Habilitación'><span class='glyphicon glyphicon-edit'></span></a> " +
                          "# if (FLG_SUSPENCION_LICENCIA == false) {#  <a class='btn btn-primary btn-xs k-grid-NuevoHabilitacionEvaluacion' data-toggle='tooltip' data-placement='bottom' title='Nueva Evaluación'><span class='glyphicon glyphicon-hourglass'></span></a>#}  # " +
                          "<a class='btn btn-primary btn-xs k-grid-EliminarHabilitacion' data-toggle='tooltip' data-placement='bottom' title='Eliminar Habilitacion'><span class='glyphicon glyphicon-trash'></span></a> " +
                          "</div>",
                title: "<div align=center>ACCIONES</div>",
                width: "60px"
            }]
    });

    var suspencion = e.data.FLG_HISTORICO;
    console.log(suspencion);

    if (suspencion == true) {
        var grid = detailRow.find(".Habilitacion").data("kendoGrid");
        grid.hideColumn("ACCIONES");
    }

    
    var prueba = true;

    detailRow.find(".Evaluacion").kendoGrid({

        dataSource: dataSourceEvaluacion,
        scrollable: false,
        sortable: true,
        detailTemplate: kendo.template($("#templateEvaluacion").html()),
        columns: [
            {
                field: "XID_EVALUACION_LIC",
                title: "XID_EVALUACION_LIC",
                hidden: true
            }, {
                field: "XID_LICENCIA",
                title: "XID_LICENCIA",
                hidden: true
            }, {
                field: "XID_TIPO_EVALUACION_LIC",
                title: "XID_TIPO_EVALUACION_LIC",
                hidden: true
            }, {
                field: "ID_TIPO_EVALUACION_LIC",
                title: "ID_TIPO_EVALUACION_LIC",
                hidden: true
            }, {
                field: "XID_TIPO_LICENCIA",
                title: "XID_TIPO_LICENCIA",
                hidden: true
            }, {
                field: "NUMERO_CERTIFICADO",
                title: "NUMERO_CERTIFICADO",
                hidden: true
            }, {
                field: "FLG_CERTIFICADO",
                title: "FLG_CERTIFICADO",
                hidden: true
            }, {
                field: "TIPO_EVALUACION",
                title: "<div align=center> TIPO EVALUACION </div>",
                template: "<div align=center>#: TIPO_EVALUACION #</div>",
                width: 150
            }, {
                field: "XFECHA_PROX_EVALUACION",
                title: "<div align=center>FECHA EVALUACION</div>",
                template: "<div align=center>#: XFECHA_PROX_EVALUACION #</div>",
                width: 100
            }, {
                field: "XFECHA_VENCIMIENTO",
                title: "<div align=center>FECHA VENCIMIENTO</div>",
                template: "<div align=center>#: XFECHA_VENCIMIENTO #</div>",
                width: 100
            }, {
                field: "XFECHA_PRORROGA",
                title: "<div align=center>FECHA PRORROGA</div>",
                template: "<div align=center>#: XFECHA_PRORROGA #</div>",
                width: 100
            }, {
                field: "FLG_CERTIFICADO",
                template: "<div align=center>" +
                          "<a class='btn btn-primary btn-xs k-grid-EditarEvaluacion' data-toggle='tooltip' data-placement='bottom' title='Editar Evaluación'><span class='glyphicon glyphicon-edit'></span></a>" +
                          "# if (FLG_CERTIFICADO == true) {# <a style='margin-left:3px;' class='btn btn-primary btn-xs k-grid-VerReporteEvaluacion' data-toggle='tooltip' data-placement='bottom' title='Ver Certificado Médico' ><span class='glyphicon glyphicon-import'></span></a> #}  # " +
                          "# if (FLG_SUSPENCION == false && FLG_CERTIFICADO == false) {# <a class='btn btn-primary btn-xs k-grid-EliminarEvaluacionLicencia' data-toggle='tooltip' data-placement='bottom' title='Eliminar Evaluación'><span class='glyphicon glyphicon-trash'></span></a> #}  #  " +
                          "# if (FLG_BTN_ACTIVO == true) {# <a style='margin-left:3px;' class='btn btn-danger btn-xs k-grid-Prorroga' data-toggle='tooltip' data-placement='bottom' title='Ingresar Fecha Prorroga' ><span class='glyphicon glyphicon-calendar'></span></a> #}  # " +
                          "</div>",
                title: "<div align=center>ACCIONES</div>",
                width: "60px"
            }
        ]
    });

    

    if (suspencion == true) {
        var gridEvaluacion = detailRow.find(".Evaluacion").data("kendoGrid");
        gridEvaluacion.hideColumn("ACCIONES");
    }

    detailRow.find(".Habilitacion").on("click", ".k-grid-NuevoHabilitacionEvaluacion", function (e) {

        e.preventDefault();
        //console.log("Nueva Eva hab");

        var grid = detailRow.find(".Habilitacion").data("kendoGrid");
        var dataItem = grid.dataItem($(e.currentTarget).closest("tr"));
        console.log(dataItem);

        var url = '/LicenciaHabilitacion/EditarEvaluacionHabilitacion?Id_Tipo_Habilitacion=' + dataItem.XID_TIPO_HABILITACION_LIC + '&Id_Habilitacion=' + dataItem.XID_HABILITACION_LIC;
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

                if (data.rpta == "1") {
                    bootbox.alert("No se han registrado todos los datos");
                    desbloqObject();
                } else {
                    desbloqObject();
                    $(seccionModal).html(data);
                    $(seccionContenedor).modal('show');
                }
            }
        });

    });

    detailRow.find(".Habilitacion").on("click", ".k-grid-EditarHabilitacion", function (e) {

        e.preventDefault();
        var grid = detailRow.find(".Habilitacion").data("kendoGrid");
        var dataItem = grid.dataItem($(e.currentTarget).closest("tr"));

        if (dataItem.FLG_HISTORICO == false) {

            var url = '/LicenciaHabilitacion/EditarHabilitacion?Id_Tipo_Licencia=' + dataItem.XID_TIPO_LICENCIA + '&Index=' + dataItem.XID_HABILITACION_LIC + '&Id_Licencia=' + dataItem.XID_LICENCIA;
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

                    if (data.rpta == "1") {
                        bootbox.alert("No se han registrado todos los datos");
                        desbloqObject();
                    } else {
                        desbloqObject();
                        $(seccionModal).html(data);
                        $(seccionContenedor).modal('show');
                    }
                }
            });

        } else {
            bootbox.alert("La Licencia se encuentra en Histórico");
        }

    });

    detailRow.find(".Habilitacion").on("click", ".k-grid-EliminarHabilitacion", function (e) {
        e.preventDefault();
        var grid = detailRow.find(".Habilitacion").data("kendoGrid");
        var dataItem = grid.dataItem($(e.currentTarget).closest("tr"));

        bootbox.confirm("<b>¿Esta seguro que desea eliminar la habilitacion?. ¡Este procedimiento es irreversible!.</b>", function (res) {
            if (res) {

                $.ajax({
                    datatype: 'json',
                    contentType: "application/json",
                    url: '/LicenciaHabilitacion/EliminarHabilitacion',
                    type: 'POST',
                    data: JSON.stringify({ Id_Habilitacion_Lic: dataItem.XID_HABILITACION_LIC }),
                    beforeSend: function () {
                        bloquoteObject();
                    },
                    success: function (data) {
                        console.log(data);
                        if (!data.rpta) {
                            errorAddModelo("divErrorLicencia", "ulListaErrorLicencia", data.errores);
                        } else {
                            $("#contenedor").modal('hide');
                            $("body").find("#gridLicencias").data('kendoGrid').dataSource.read();
                            $("body").find("#gridLicencias").data('kendoGrid').refresh();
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

    detailRow.find(".Evaluacion").on("click", ".k-grid-EditarEvaluacion", function (e) {
        e.preventDefault();
        var grid = detailRow.find(".Evaluacion").data("kendoGrid");
        var dataItem = grid.dataItem($(e.currentTarget).closest("tr"));
        

            var url = '/LicenciaHabilitacion/EditarEvaluacion?Id_Tipo_Licencia=' + dataItem.XID_TIPO_LICENCIA + '&Index=' + dataItem.XID_EVALUACION_LIC + '&Id_Licencia=' + dataItem.XID_LICENCIA;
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

                    if (data.rpta == "1") {
                        bootbox.alert("No se han registrado todos los datos");
                        desbloqObject();
                    } else {
                        desbloqObject();
                        $(seccionModal).html(data);
                        $(seccionContenedor).modal('show');
                    }
                }
            });
        
    });

    
    detailRow.find(".Evaluacion").on("click", ".k-grid-VerReporteEvaluacion", function (e) {
        e.preventDefault();
        var grid = detailRow.find(".Evaluacion").data("kendoGrid");
        var dataItem = grid.dataItem($(e.currentTarget).closest("tr"));
        console.log(dataItem.NUMERO_CERTIFICADO);

        if (dataItem.NUMERO_CERTIFICADO == 0) {
            bootbox.alert("NO SE HA ENCONTRADO EL APTO MEDICO ASOCIADO A LA EVALUACION.");
        } else {
            modalAjaxReporte("/LicenciaHabilitacion/VerRptEvaluacionAsoc", { XID_NRO_EVAL_FICHA: dataItem.NUMERO_CERTIFICADO });
        }
    });


    detailRow.find(".Evaluacion").on("click", ".k-grid-EliminarEvaluacionLicencia", function (e) {
        e.preventDefault();
        var grid = detailRow.find(".Evaluacion").data("kendoGrid");
        var dataItem = grid.dataItem($(e.currentTarget).closest("tr"));

        bootbox.confirm("<b>¿Esta seguro que desea eliminar la evaluación?. ¡Este procedimiento es irreversible!.</b>", function (res) {
            if (res) {

                $.ajax({
                    datatype: 'json',
                    contentType: "application/json",
                    url: '/LicenciaHabilitacion/EliminarEvaluacionLic',
                    type: 'POST',
                    data: JSON.stringify({ Id_Evaluacion: dataItem.XID_EVALUACION_LIC }),
                    beforeSend: function () {
                        bloquoteObject();
                    },
                    success: function (data) {
                        console.log(data);
                        if (!data.rpta) {
                            errorAddModelo("divErrorLicencia", "ulListaErrorLicencia", data.errores);
                        } else {
                            $("#contenedor").modal('hide');
                            $("body").find("#gridLicencias").data('kendoGrid').dataSource.read();
                            $("body").find("#gridLicencias").data('kendoGrid').refresh();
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

    //fecha de vencimiento prorroga
    detailRow.find(".Evaluacion").on("click", ".k-grid-Prorroga", function (e) {
        e.preventDefault();
        var grid = detailRow.find(".Evaluacion").data("kendoGrid");
        var dataItem = grid.dataItem($(e.currentTarget).closest("tr"));


        var url = '/LicenciaHabilitacion/EditarFechaProrroga?Id_Tipo_Licencia=' + dataItem.XID_TIPO_LICENCIA + '&Index=' + dataItem.XID_EVALUACION_LIC + '&Id_Licencia=' + dataItem.XID_LICENCIA;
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

                if (data.rpta == "1") {
                    bootbox.alert("No se han registrado todos los datos");
                    desbloqObject();
                } else {
                    desbloqObject();
                    $(seccionModal).html(data);
                    $(seccionContenedor).modal('show');
                }
            }
        });

    });


    function VerReporte(e) {
        var dataItem = this.dataItem($(e.currentTarget).closest("tr"));
        console.log(dataItem);
        console.log(dataItem.XNUMERO_CERTIFICADO);

        $.ajax({
            datatype: 'json',
            url: '/EvaluacionMedica/VerEvaluacionMedicaRpt',
            type: 'POST',
            contentType: "application/json",
            data: JSON.stringify({
                XID_NRO_EVAL_FICHA: dataItem.XNUMERO_CERTIFICADO,
                XOPCIONEVALMED: $("#txtAsociado").val()
            }),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {
                console.log(data);

                if (!data.rpta) {
                    //errorAddModelo("divError", "ulListaError", data.errores);

                } else {
                    //$("#reporteAsociado").html('<object data="data:application/pdf;base64,' + data.beReporte + '" style=" width: 100%; min-height: 500px;" type="application/pdf"></object>');
                    ViewReport("reporteAsociado", data.beReporte);
                    //$("#reporteAsociado").html(data.beReporte);
                }

                desbloqObject();
            }
        }).fail(function (jqxhr, textStatus, error) {
            var err = textStatus + ', ' + error;
            desbloqObject();
        });

    }



}

function cargarGridVinculoLaboral() {
    $("#gridVinculoLaboral").html('');


    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                type: "POST",
                url: "/VinculoLaboral/ListarVincunloLaboral_Licencia",
                contentType: "application/json",
                dataType: 'json'
            },
            parameterMap: function (options, operation) {
                return JSON.stringify({ objId_Personal_Aeronautico: $('#XID_PERSONAL_AERONAUTICO').val(), page: options.page, pageSize: options.pageSize });
            }
        },
        schema: {
            data: "l_GEND_PERSONAL_AERONAUTICO",
            total: "pageSize",
            type: 'json',
            model: {
                fields: {
                    XID_VINCULO_LABORAL_PJ_PA: { type: "string" },
                    XID_PERSONA_JURIDICA: { type: "string" },
                    RAZON_SOCIAL: { type: "string" },
                    DESCRIPCION_FUNCION: { type: "string" },
                    XID_PERSONAL_AERONAUTICO: { type: "string" },
                    XID_TIPO_FUNCION: { type: "string" },
                    XFECHA_INICIO: { type: "string" },
                    XFECHA_TERMINO: { type: "string" },
                    ESTADO: { type: "string" },
                    FLG_ESTADO: { type: "boolean" }
                }
            }
        },
        pageSize: 10,
        serverPaging: true,
        serverFiltering: true,
        serverSorting: true
    });

    var grid = $("#gridVinculoLaboral").kendoGrid({

        dataSource: dataSource,
        scrollable: true,
        //pageable: true,
        //selectable: "multiple",
        //height: 400,
        columns: [
            {
                field: "XID_VINCULO_LABORAL_PJ_PA",
                title: "XID_VINCULO_LABORAL_PJ_PA",
                hidden: true
            }, {
                field: "XID_PERSONA_JURIDICA",
                title: "XID_PERSONA_JURIDICA",
                hidden: true
            }, {
                field: "XID_PERSONAL_AERONAUTICO",
                title: "XID_PERSONAL_AERONAUTICO",
                hidden: true
            }, {
                field: "XID_TIPO_FUNCION",
                title: "XID_TIPO_FUNCION",
                hidden: true
            }, {
                field: "RAZON_SOCIAL",
                title: "EMPRESA"
            }, {
                field: "DESCRIPCION_FUNCION",
                title: "FUNCIÓN"
            }, {
                field: "XFECHA_INICIO",
                title: "FEC. INICIO",
                width: "130px"
            }, {
                field: "XFECHA_TERMINO",
                title: "FEC. TERMINO",
                width: "130px"
            }, {
                field: "ESTADO",
                title: "ESTADO",
                width: "130px"
            }]
    }).data("kendoGrid");

}


function detailInitHabilitacion(e) {
    var dataSourceEvaluacion = new kendo.data.DataSource({
        transport: {
            read: {
                type: "POST",
                url: "/LicenciaHabilitacion/ListarEvaluacionHabilitacion",
                contentType: "application/json",
                dataType: 'json'
            },
            parameterMap: function (options, operation) {
                return JSON.stringify({ objId_Habilitacion: e.data.XID_HABILITACION_LIC });
            }
        },
        schema: {
            data: "l_GENM_EVALUACION_HABILITACION",
            total: "pageSize",
            type: 'json',
            model: {
                fields: {
                    XID_EVALUACION_HABILITACION: { type: "string" },
                    XID_HABILITACION_LIC: { type: "string" },
                    XID_TIPO_EVALUACION_LIC: { type: "string" },
                    XID_TIPO_HABILITACION_LIC: { type: "string" },
                    TIPO_EVALUACION: { type: "string" },
                    XFECHA_EXPEDICION: { type: "string" },
                    XFECHA_VENCIMIENTO: { type: "string" },
                    XFECHA_PRORROGA: { type: "string" },
                    FLG_ESTADO: { type: "boolean" }


                }
            }
        },
        serverFiltering: true,
        serverSorting: true
    });


    var detailRow = e.detailRow;
    detailRow.find(".tabstrip").kendoTabStrip({
        animation: {
            open: { effects: "fadeIn" }
        }
    });

  


    detailRow.find(".EvaluacionHabilitacion").kendoGrid({

        dataSource: dataSourceEvaluacion,
        scrollable: false,
        sortable: true,
        detailTemplate: kendo.template($("#templateEvaluacion").html()),
        columns: [
            {
                field: "XID_EVALUACION_HABILITACION",
                title: "XID_EVALUACION_HABILITACION",
                hidden: true
            }, {
                field: "XID_HABILITACION_LIC",
                title: "XID_HABILITACION_LIC",
                hidden: true
            }, {
                field: "XID_TIPO_EVALUACION_LIC",
                title: "XID_TIPO_EVALUACION_LIC",
                hidden: true
            }, {
                field: "XID_TIPO_HABILITACION_LIC",
                title: "XID_TIPO_HABILITACION_LIC",
                hidden: true
            },{
                field: "TIPO_EVALUACION",
                template: "<div align=center>#: TIPO_EVALUACION #</div>",
                title: "<div align=center>TIPO EVALUACION</div>",
                width: 150
            }, {
                field: "XFECHA_PROX_EVALUACION",
                title: "<div align=center>FECHA EXPEDICION</div>",
                template: "<div align=center>#: XFECHA_PROX_EVALUACION #</div>",
                width: 100
            }, {
                field: "XFECHA_VENCIMIENTO",
                title: "<div align=center>FECHA VENCIMIENTO</div>",
                template: "<div align=center>#: XFECHA_VENCIMIENTO #</div>",
                width: 100
            }, {
                field: "XFECHA_PRORROGA",
                title: "<div align=center>FECHA PRORROGA</div>",
                template: "<div align=center>#: XFECHA_PRORROGA #</div>",
                width: 100
            }, {
                field: "FLG_ESTADO",
                title: "<div align=center>ACTIVO</div>",
                template: "# if (FLG_ESTADO == true) {# <div align=center> <input type='checkbox' checked='checked' disabled='disabled'/></div> # } else {# <div align=center> <input type='checkbox' disabled='disabled'/> </div> #} #",
                width: 60
            }, {
                field: "FLG_CERTIFICADO",
                template: "<div align=center>" +
                          "<a class='btn btn-primary btn-xs k-grid-EditarEvaluacionHabilitacion' data-toggle='tooltip' data-placement='bottom' title='Editar Evaluación'><span class='glyphicon glyphicon-edit'></span></a> " +
                          "# if (FLG_SUSPENCION == false) {# <a class='btn btn-primary btn-xs k-grid-EliminarEvaluacionHabilitacion' data-toggle='tooltip' data-placement='bottom' title='Eliminar Evaluación'><span class='glyphicon glyphicon-trash'></span></a> #} #" +
                          "</div>",
                title: "<div align=center>ACCIONES</div>",
                width: "60px"
            }]
    });

    var suspencion = e.data.FLG_HISTORICO;
    console.log(suspencion);

    if (suspencion == true) {
        var grid = detailRow.find(".EvaluacionHabilitacion").data("kendoGrid");
        grid.hideColumn("ACCIONES");
    }

    detailRow.find(".EvaluacionHabilitacion").on("click", ".k-grid-EditarEvaluacionHabilitacion", function (e) {
        e.preventDefault();
        var grid = detailRow.find(".EvaluacionHabilitacion").data("kendoGrid");
        var dataItem = grid.dataItem($(e.currentTarget).closest("tr"));

        var url = '/LicenciaHabilitacion/EditarEvaluacionHabilitacion?Id_Tipo_Habilitacion=' + dataItem.XID_TIPO_HABILITACION_LIC + '&Index=' + dataItem.XID_EVALUACION_HABILITACION + '&Id_Habilitacion=' + dataItem.XID_HABILITACION_LIC;
        var divModal = $(this).attr('data-div');
        var divContenedor = $(this).attr('data-contenedor');

        var seccionModal = ".seccionModal";
        var seccionContenedor = ".contenedor";

        if (divModal) {
            seccionModal = "#" + divModal;
        }

        if (divContenedor) {
            seccionsContenedor = "#" + divContenedor;
        }

        $.ajax({
            url: url,
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {

                if (data.rpta == "1") {
                    bootbox.alert("No se han registrado todos los datos");
                    desbloqObject();
                } else {
                    desbloqObject();
                    $(seccionModal).html(data);
                    $(seccionContenedor).modal('show');
                }
            }
        });

    });

    detailRow.find(".EvaluacionHabilitacion").on("click", ".k-grid-EliminarEvaluacionHabilitacion", function (e) {
        e.preventDefault();
        var grid = detailRow.find(".EvaluacionHabilitacion").data("kendoGrid");
        var dataItem = grid.dataItem($(e.currentTarget).closest("tr"));

        bootbox.confirm("<b>¿Esta seguro que desea eliminar la evaluación?. ¡Este procedimiento es irreversible!.</b>", function (res) {
            if (res) {

                $.ajax({
                    datatype: 'json',
                    contentType: "application/json",
                    url: '/LicenciaHabilitacion/EliminarEvaluacionHab',
                    type: 'POST',
                    data: JSON.stringify({ Id_Evaluacion: dataItem.XID_EVALUACION_HABILITACION }),
                    beforeSend: function () {
                        bloquoteObject();
                    },
                    success: function (data) {
                        console.log(data);
                        if (!data.rpta) {
                            errorAddModelo("divErrorLicencia", "ulListaErrorLicencia", data.errores);
                        } else {
                            $("#contenedor").modal('hide');
                            $("body").find("#gridLicencias").data('kendoGrid').dataSource.read();
                            $("body").find("#gridLicencias").data('kendoGrid').refresh();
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

}

