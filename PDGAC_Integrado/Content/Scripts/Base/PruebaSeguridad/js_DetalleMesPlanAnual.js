$(document).ready(function () {
    
    $("#btnReProgramarPlaAnual").click(function () {
        var grid = $("#gridFiltroListaInspeccionMes").data("kendoGrid");
        var itemData = grid.dataItem(grid.select());
        if (itemData != null) {
            bootbox.confirm("¿Segúro de reprogramar la inspección seleccionada?", function (result) {
                if (result) {
                    var url = $("#btnReProgramarPlaAnual").attr('data-url');

                    modalAjaxRequestGet(url, "", "", "Index=" + itemData.XID_PLAN_ANUAL_PS + "&Id_Inspector=" + itemData.ID_INSPECTOR);
                }
            });
        }
        else {
            bootbox.alert("Seleccione un registro de la tabla");
        }
    });


    $("#btnDesaprobarPlaAnual").click(function () {
        var grid = $("#gridFiltroListaInspeccionMes").data("kendoGrid");
        var itemData = grid.dataItem(grid.select());
        if (itemData != null) {
            bootbox.confirm("¿Segúro de desaprobar la inspección seleccionada?", function (result) {
                if (result) {
                    var url = $("#btnDesaprobarPlaAnual").attr('data-url');
                    bootbox.dialog({
                        title: '<i class="fa fa-navicon"></i> Desaprobar Inspección',
                        message: '<div class="row">  ' +
                            '<div class="col-md-12"> ' +
                            '<form class="form-horizontal"> ' +
                            '<div class="form-group"> ' +
                            '<label class="control-label asterisco" for="txtObservacion">&nbsp;&nbsp;&nbsp;Motivo de Desaprobación</label></br> ' +
                            '<div class="col-md-12"> ' +
                            ' <textarea class="form-control input-md" rows="5" id="txtObservacion"></textarea>' +
                            '</div> ' +
                            '</div>' +
                            '</form> </div>  </div>',
                        buttons: {
                            cancel: {
                                label: '<i class="fa fa-close"></i> Cancelar',
                                className: 'btn-default'
                            },
                            success: {
                                label: '<i class="fa fa-check-circle"></i> Guardar',
                                className: "btn-primary",
                                callback: function () {
                                    if ($.trim($("#txtObservacion").val()).length > 0) {
                                       
                                        var o_T_Genm_Plan_Anual_PS = {
                                            XID_PLAN_ANUAL_PS: itemData.XID_PLAN_ANUAL_PS,
                                            OBSERVACION: $.trim($("#txtObservacion").val())
                                        }

                                        $.ajax({
                                            datatype: 'json',
                                            url: url,
                                            type: 'POST',
                                            contentType: "application/json",
                                            data: JSON.stringify({
                                                o_T_Genm_Plan_Anual_PS: o_T_Genm_Plan_Anual_PS/*
                                                DesaprobarInspeccion: itemData.XID_PLAN_ANUAL_PS,
                                                Detalle: $.trim($("#txtObservacion").val())*/
                                            }),
                                            beforeSend: function () {
                                                bloquoteModal();
                                            },
                                            success: function (data) {
                                                if (!data.rpta) {
                                                    errorAddModelo("divError", "ulListaError", data.errores);
                                                } else {
                                                    $('#gridFiltroListaInspeccionMes').data('kendoGrid').dataSource.read();
                                                    $('#gridFiltroListaInspeccionMes').data('kendoGrid').refresh();
                                                }
                                                $("#btnBuscarPlanAnual").click();
                                                desbloqModal();
                                            }
                                        }).fail(function (jqxhr, textStatus, error) {
                                            var err = textStatus + ', ' + error;
                                            desbloqObject();
                                        });

                                    }
                                    else {
                                        bootbox.alert("Debe ingresar una observación");
                                        return false;
                                    }
                                }
                            }
                        }
                    });
                }
            });
        }
        else {
            bootbox.alert("Seleccione un registro de la tabla");
        }
    });

    gridFiltroListaInspeccionMes();
});




function gridFiltroListaInspeccionMes() {
    $("#gridFiltroListaInspeccionMes").html('');

    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                type: "POST",
                url: "/PruebaSeguridad/ListaInspecionesMes",
                contentType: "application/json",
                dataType: 'json'
            },
            parameterMap: function (options, operation) {

                var o_T_Genm_Plan_Anual_PS = {
                    XID_GIRO: $("#FrmListaInspeccionAnualMes input[name=XID_GIRO]").val(),
                    XID_HABILITACION: $("#FrmListaInspeccionAnualMes input[name=XID_HABILITACION]").val(),
                    XID_PERSONA_JURIDICA: $("#FrmListaInspeccionAnualMes input[name=XID_PERSONA_JURIDICA]").val(),
                    XID_MES: $("#FrmListaInspeccionAnualMes input[name=XID_MES]").val(),
                    XID_CIUDAD: $("#FrmListaInspeccionAnualMes input[name=XID_CIUDAD]").val(),
                    XID_TIPO_PRUEBA_SEGURIDAD: $("#FrmListaInspeccionAnualMes input[name=XID_TIPO_PRUEBA_SEGURIDAD]").val(),
                    XID_PLAN_PRUEBA_SEGURIDAD: $("#XID_PLAN_PRUEBA_SEGURIDAD").val(),
                    ID_ESTADO_PRUEBA_SEGURIDAD: $("#FrmListaInspeccionAnualMes input[name=ID_ESTADO_PRUEBA_SEGURIDAD]").val(),
                    ID_INSPECTOR: $("#FrmListaInspeccionAnualMes input[name=ID_INSPECTOR]").val()
                };

                return JSON.stringify({ o_T_Genm_Plan_Anual_DS: o_T_Genm_Plan_Anual_PS, page: options.page, pageSize: options.pageSize });
            }
        },
        schema: {
            data: "l_T_Genm_Plan_Anual_DS",
            total: "pageSize",
            type: 'json',
            model: {
                fields: {
                    XID_PLAN_ANUAL_PS: { type: "string" },
                    XID_PLAN_PRUEBA_SEGURIDAD: { type: "string" },
                    ID_INSPECTOR: { type: "string" },
                    DESCRIPCION_MES: { type: "string" },
                    DESCRIPCION_PRUEBA: { type: "string" },
                    DESCRIPCION_ESTADO: { type: "string" },
                    DESCRIPCION_PLAN_PRUEBA: { type: "string" },
                    NOMBRE_INSPECTOR: { type: "string" }
                }
            }
        },
        pageSize: 10,
        serverPaging: true,
        serverFiltering: true,
        serverSorting: true
    });

    var grid = $("#gridFiltroListaInspeccionMes").kendoGrid({
        dataSource: dataSource,
        scrollable: true,
        pageable: true,
        selectable: "multiple",
        columns: [
            {
                field: "XID_PLAN_ANUAL_PS",
                hidden: true
            }, {
                field: "XID_PLAN_PRUEBA_SEGURIDAD",
                hidden: true
            }, {
                field: "ID_INSPECTOR",
                hidden: true
            }, {
                field: "DESCRIPCION_MES",
                title: "MES",
                flex: 1
            }, {
                field: "NOMBRE_INSPECTOR",
                title: "INSPECTOR",
                flex: 1
            }, {
                field: "DESCRIPCION_PRUEBA",
                title: "TIPO PRUEBA",
                flex: 1
            }, {
                field: "DESCRIPCION_ESTADO",
                title: "ESTADO PLAN",
                flex: 1
            }, {
                field: "DESCRIPCION_PLAN_PRUEBA",
                title: "ESTADO PRUEBA",
                flex: 1
            }]
    }).data("kendoGrid");

}