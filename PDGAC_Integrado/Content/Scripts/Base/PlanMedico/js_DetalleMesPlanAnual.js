$(document).ready(function () {

    $("#btnReProgramarPlaAnual").click(function () {
        var grid = $("#gridFiltroListaInspeccionMes").data("kendoGrid");
        var itemData = grid.dataItem(grid.select());
        if (itemData != null) {
            bootbox.confirm("¿Segúro de reprogramar la inspección seleccionada?", function (result) {
                if (result) {
                    var url = $("#btnReProgramarPlaAnual").attr('data-url');

                    modalAjaxRequestGet(url, "", "", "Index=" + itemData.XID_PLAN_ANUAL_MEDICO + "&Id_Mes=" + itemData.ID_MES);
                }
            });
        }
        else {
            bootbox.alert("Seleccione un registro de la tabla");
        }
    });

    $("#btnAprobarxInspeccion").click(function () {
        var grid = $("#gridFiltroListaInspeccionMes").data("kendoGrid");
        var itemData = grid.dataItem(grid.select());
        if (itemData != null) {
            bootbox.confirm("¿Seguro de aprobar la inspección seleccionada?", function (result) {
                if (result) {

                    $.ajax({
                        datatype: 'json',
                        url: $("#btnAprobarxInspeccion").attr('data-url'),
                        type: 'POST',
                        contentType: "application/json",
                        data: JSON.stringify({
                            PersonaJuridica: $.trim($("#XID_PERSONA_JURIDICA").data("kendoComboBox").value()),
                            Giro: $.trim($("#XID_GIRO").data("kendoComboBox").value()),
                            Aerodromo: $.trim($("#XID_AERODROMO").data("kendoComboBox").value()),
                            Plan: $.trim($("#XID_PLAN_MEDICO").val()),
                            Persona: $.trim($("#ID_PERSONA_NATURAL").data("kendoComboBox").value()),
                            Id_Plan_Anual: itemData.XID_PLAN_ANUAL_MEDICO
                        }),
                        beforeSend: function () {
                            bloquoteObject();
                        },
                        success: function (data) {

                            if (!data.rpta) {
                                bootbox.alert(data.message);
                            } else {
                                $('#gridFiltroListaInspeccionMes').data('kendoGrid').dataSource.read();
                                $('#gridFiltroListaInspeccionMes').data('kendoGrid').refresh();

                                $("#btnBuscarPlanAnual").click();
                                bootbox.alert('Se aprobó la inspección ');
                            }
                            desbloqObject();
                        }
                    }).fail(function (jqxhr, textStatus, error) {
                        var err = textStatus + ', ' + error;
                        desbloqObject();
                    });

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
            bootbox.confirm("¿Seguro de desaprobar la inspección seleccionada?", function (result) {
                if (result) {
                    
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
                                        
                                        var o_T_Genm_Plan_Anual = {
                                            XID_PLAN_ANUAL_MEDICO: itemData.XID_PLAN_ANUAL_MEDICO,
                                            ID_MES: 0,
                                            ID_ESTADO_PLAN: 3,
                                            OBSERVACION: $.trim($("#txtObservacion").val())
                                        }

                                        $.ajax({
                                            datatype: 'json',
                                            url: "/PlanMedico/SaveEstadoPlanMedico",
                                            type: 'POST',
                                            contentType: "application/json",
                                            data: JSON.stringify({
                                                o_T_Genm_Plan_Anual: o_T_Genm_Plan_Anual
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
                url: "/PlanMedico/ListaInspecionesMes",
                contentType: "application/json",
                dataType: 'json'
            },
            parameterMap: function (options, operation) {

                var o_T_Genm_Plan_Anual_Medico = {
                    XID_PLAN_MEDICO: $("#XID_PLAN_MEDICO").val(),
                    XID_GIRO: $("#FrmListaInspeccionAnualMes input[name=XID_GIRO]").val(),
                    XID_HABILITACION: $("#FrmListaInspeccionAnualMes input[name=XID_HABILITACION]").val(),
                    XID_PERSONA_JURIDICA: $("#FrmListaInspeccionAnualMes input[name=XID_PERSONA_JURIDICA]").val(),
                    ID_AERODROMO: $("#FrmListaInspeccionAnualMes input[name=ID_AERODROMO]").val(),
                    XID_MES: $("#FrmListaInspeccionAnualMes input[name=XID_MES]").val(),                    
                    XID_TIPO_INSPECCION_MEDICO: $("#FrmListaInspeccionAnualMes input[name=XID_TIPO_INSPECCION_MEDICO]").val(),                    
                    ID_EST_PLAN_ANUAL_MEDICO: $("#FrmListaInspeccionAnualMes input[name=ID_EST_PLAN_ANUAL_MEDICO]").val(),
                    ID_PERSONA_NATURAL: $("#FrmListaInspeccionAnualMes input[name=ID_PERSONA_NATURAL]").val()
                };

                return JSON.stringify({ o_T_Genm_Plan_Anual_Medico: o_T_Genm_Plan_Anual_Medico, page: options.page, pageSize: options.pageSize });
            }
        },
        schema: {
            data: "l_T_Genm_Plan_Anual_Medico",
            total: "pageSize",
            type: 'json',
            model: {
                fields: {
                    XID_PLAN_ANUAL_MEDICO: { type: "string" },
                    XID_PLAN_MEDICO: { type: "string" },
                    ID_MES: { type: "string" },
                    DESCRIPCION_MES: { type: "string" },
                    DESCRIPCION_INSPECCION: { type: "string" },
                    DESCRIPCION_ESTADO: { type: "string" },
                    ESTADO_INSPECCION: { type: "string" },
                    OBSERVACION: { type: "string" },
                    LOGIN: { type: "string" }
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
                field: "XID_PLAN_ANUAL_MEDICO",
                hidden: true
            }, {
                field: "XID_PLAN_MEDICO",
                hidden: true
            }, {
                field: "ID_MES",
                hidden: true
            }, {
                field: "DESCRIPCION_MES",
                title: "MES",
                width: "120px"
            }, {
                field: "DESCRIPCION_INSPECCION",
                title: "TIPO INSPECCIÓN",
                width: "170px"
            }, {
                field: "DESCRIPCION_ESTADO",
                title: "ESTADO PLAN",
                width: "150px"
            }, {
                field: "ESTADO_INSPECCION",
                title: "ESTADO INSPECCIÓN",
                width: "170px"
            }, {
                field: "OBSERVACION",
                title: "OBSERVACIÓN",
                flex: 1
            }, {
                field: "LOGIN",
                title: "LOGIN",
                width: "100px"
            }]
    }).data("kendoGrid");

}