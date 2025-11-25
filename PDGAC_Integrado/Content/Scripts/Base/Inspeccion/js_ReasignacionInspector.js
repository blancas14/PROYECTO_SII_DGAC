$(document).ready(function () {

    var anioactual = $("#txtAnioActual").val()

    $("#FECHA_INICIO").css("width", "100%").kendoDatePicker({
        min: new Date(anioactual, 00, 01),
        max: new Date(anioactual, 11, 31)
    }).data("kendoDatePicker");

    $("#FECHA_FIN").css("width", "100%").kendoDatePicker({
        min: new Date(anioactual, 00, 01),
        max: new Date(anioactual, 11, 31)
    }).data("kendoDatePicker");

    if ($("#FECHA_INICIO").data("kendoDatePicker").value() == null || $("#FECHA_INICIO").val() == "01/01/1900") {
        $("#FECHA_INICIO").data("kendoDatePicker").value("");
        $("#FECHA_INICIO").val('');
    }
    if ($("#FECHA_FIN").data("kendoDatePicker").value() == null || $("#FECHA_FIN").val() == "01/01/1900") {
        $("#FECHA_FIN").data("kendoDatePicker").value("");
        $("#FECHA_FIN").val('');
    }

    $("#X_PERSONA_JURIDICA").css({ "width": "100%", "height": "auto" }).kendoMultiSelect({
        filter: "contains",
        dataTextField: "RAZON_SOCIAL",
        dataValueField: "XPERSONAJURIDICA",
        change: function (e) {
            var url = "/Inspeccion/ComboPersonaJuridicaGiroHab?XID_PERSONA_JURIDICA=" + this.value() + "&XID_INSPECTOR=" + $("#txtInspectorDS").val();
            $.getJSON(url, function (data) {
                var options = [];
                $.each(data.T_GENM_GIRO, function (i, item) {
                    options.push({
                        XGIRO: item.XGIRO,
                        DESCRIPCION: item.DESCRIPCION
                    });
                });
                var multiSelect = $("#X_GIRO").data("kendoMultiSelect");
                multiSelect.setDataSource(options);
                multiSelect.value([]);
            });
        }
        
    });

    $("#X_GIRO").css({ "width": "100%", "height": "auto" }).kendoMultiSelect({
        dataTextField: "DESCRIPCION",
        dataValueField: "XGIRO",
        filter: "contains"
    });
    
    $("#X_INSPECTOR").css("width", "100%").kendoComboBox({
        filter: "contains",
        dataTextField: "XNOMBRECOMPLETO",
        dataValueField: "XIDINSPECTOR",
        open: function () {
            $("#X_INSPECTOR").data("kendoComboBox").value("");
            $("#X_INSPECTOR").data("kendoComboBox").text("");
        },
        change: function () {
            var cmb = this;
            console.log(cmb);
            // selectedIndex of -1 indicates custom value
            if (cmb.selectedIndex < 0) {
                cmb.value('');                    
            }
        }
    });

    
    
    CargarConsultaInspeccion();

    $("#btnBuscarInspecciones").click(function () {

        if ($("#X_PERSONA_JURIDICA").data("kendoMultiSelect").value() == null || $("#X_PERSONA_JURIDICA").data("kendoMultiSelect").value() == "") {
            bootbox.alert("Debe seleccionar la Razón Social");
        }
        else if ($("#X_GIRO").data("kendoMultiSelect").value() == null || $("#X_GIRO").data("kendoMultiSelect").value() == "") {
            bootbox.alert("Debe seleccionar el Giro");
        }
        else {            
            console.log('1');
            CargarConsultaInspeccion();
            //$('#gridConsultaInspeccion').data('kendoGrid').dataSource.read();
            //$('#gridConsultaInspeccion').data('kendoGrid').refresh();                
        }

    });



    $("#btnAsignarInspector").bind("click", function () {

        var grid = $("#gridConsultaInspeccion").data("kendoGrid");
        var selectedRows = $(".k-state-selected", "#gridConsultaInspeccion");

        var selectedItem = grid.dataItem(selectedRows[0]);
        if (selectedItem != undefined) {
            if (validDatosAsignacionInspector()) {
                bootbox.confirm("¿Desea asignar las inspecciones seleccionadas al nuevo inspector?", function (res) {
                    if (res) {
                        var ListInspecciones = [];
                        $.each(checkedIds, function (index, item) {

                            var T_GENM_INSPECCION = {
                                ID_ACTIVIDAD_DS: item.ID_ACTIVIDAD_DS,
                                ID_PLAN_VIGI_ANUAL_DS: item.ID_PLAN_VIGI_ANUAL_DS,
                                ID_PLAN_VIGILANCIA_DS: item.ID_PLAN_VIGILANCIA_DS,
                                ID_PERSONA_JURIDICA: item.ID_PERSONA_JURIDICA,
                                ID_GIRO: item.ID_GIRO,
                                ID_HABILITACION: item.ID_HABILITACION,
                                ID_TIPO_INSPECCION: item.ID_TIPO_INSPECCION,
                                FECHA_INICIO: $("#FECHA_INICIO").val(),
                                FECHA_FIN: $("#FECHA_FIN").val(),
                                X_INSPECTOR: $("#X_INSPECTOR").data("kendoComboBox").value(),
                                ID_TIPO_ACTIVIDAD_DS: item.ID_TIPO_ACTIVIDAD_DS,
                                X_INSPECTOR_OTRO: $("#txtInspectorDS").val(),
                                XID_TIPO_INSPECTOR_DS: $("#txtIdInspectorEmpsDS").val(),
                                FLG_ESTADO: null,
                                ID_USUARIO_REG: null,
                                FEC_REG: null,
                                ID_USUARIO_ACT: null,
                                FEC_ACT: null
                            }

                            ListInspecciones.push(T_GENM_INSPECCION);
                        });
                        console.log(ListInspecciones);

                        $.ajax({
                            datatype: 'json',
                            contentType: "application/json",
                            url: '/Inspeccion/SaveReasignacionInspector',
                            type: 'POST',
                            data: JSON.stringify({ objInspecciones: ListInspecciones }),
                            beforeSend: function () {
                                bloquoteObject();
                            },
                            success: function (data) {
                                console.log(data);
                                if (!data.rpta) {
                                    errorAddModelo("divErrorReasignacionInspector", "ulListaErrorReasignacionInspector", data.errores);
                                } else {
                                    //window.location = "/EnviarRegistroPADM/Index";
                                    CargarConsultaInspeccion();
                                    //$('#gridConsultaInspeccion').data('kendoGrid').dataSource.read();
                                    //$('#gridConsultaInspeccion').data('kendoGrid').refresh();
                                    console.log('aaa');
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
        }
        else {            
            bootbox.alert("Seleccione un registro de la tabla");
        }

    });

    $("#btnRegistrarBajaInspector").bind("click", function () {
             
        bootbox.confirm("¿Desea dar de baja al inspector?", function (res) {
            if (res) {                
                var T_GENM_INSPECCION = {
                    XDIRECCION_COORDINACION: $("#txtCoordTec").val(),
                    X_INSPECTOR_OTRO: $("#txtInspectorDS").val(),
                    XID_TIPO_INSPECTOR_DS: $("#txtIdInspectorEmpsDS").val(),
                    FLG_ESTADO: null,
                    ID_USUARIO_REG: null,
                    FEC_REG: null,
                    ID_USUARIO_ACT: null,
                    FEC_ACT: null
                }

                console.log(T_GENM_INSPECCION);
                
                $.ajax({
                    datatype: 'json',
                    contentType: "application/json",
                    url: '/Inspeccion/SaveBajaInspector',
                    type: 'POST',
                    data: JSON.stringify({ objInspecciones: T_GENM_INSPECCION }),
                    beforeSend: function () {
                        bloquoteObject();
                    },
                    success: function (data) {

                        console.log(data);
                        if (!data.rpta) {
                            errorAddModelo("divErrorReasignacionInspector", "ulListaErrorReasignacionInspector", data.errores);
                        } else {
                            $("#contenedor").modal('hide');
                            $('#gridTipoInspectorEmpCoordDS').data('kendoGrid').dataSource.read();
                            $('#gridTipoInspectorEmpCoordDS').data('kendoGrid').refresh();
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

var checkedIds = {};

//on click of the checkbox:
function selectRow() {
    var checked = this.checked,
    row = $(this).closest("tr"),
    grid = $("#gridConsultaInspeccion").data("kendoGrid"),
    dataItem = grid.dataItem(row);


    if (checked) {
        //-select the row
        row.addClass("k-state-selected");
        checkedIds[dataItem.id] = { "ID_ACTIVIDAD_DS": dataItem.ID_ACTIVIDAD_DS, "ID_PLAN_VIGI_ANUAL_DS": dataItem.ID_PLAN_VIGI_ANUAL_DS, "ID_PLAN_VIGILANCIA_DS": dataItem.ID_PLAN_VIGILANCIA_DS, "ID_PERSONA_JURIDICA": dataItem.ID_PERSONA_JURIDICA, "ID_GIRO": dataItem.ID_GIRO, "ID_HABILITACION": dataItem.ID_HABILITACION, "ID_TIPO_INSPECCION": dataItem.ID_TIPO_INSPECCION, "ID_TIPO_ACTIVIDAD_DS": dataItem.ID_TIPO_ACTIVIDAD_DS };
        console.log(checkedIds);
    } else {
        //-remove selection
        delete checkedIds[dataItem.id];
        row.removeClass("k-state-selected");
        console.log(checkedIds);
    }
}


function CargarConsultaInspeccion() {
    $("#gridConsultaInspeccion").html('');
    

    $.ajax({
        datatype: 'json',
        url: '/Inspeccion/ConsultaInspecciones',
        type: 'POST',
        contentType: "application/json",
        data: JSON.stringify({ objPersonaJuridica: $("#X_PERSONA_JURIDICA").data("kendoMultiSelect").value(), objGiro: $("#X_GIRO").data("kendoMultiSelect").value(), objInspector: $('#txtInspectorDS').val() }),
        beforeSend: function () {
            bloquoteObject();
        },
        success: function (data) {
            //console.log(data);
            var count = $(data.l_T_Gend_Actividad_DS).length;
            if (count == 0 && $("#X_PERSONA_JURIDICA").data("kendoMultiSelect").value() != "" && $("#X_GIRO").data("kendoMultiSelect").value() != "") {
                bootbox.alert("No se encontraron inspecciones");
            }

            var dataSource = new kendo.data.DataSource({
                batch: true,
                //pageSize: 20,
                data: data.l_T_Gend_Actividad_DS,
                schema: {
                    model: {
                        id: "ID_ACTIVIDAD_DS",                        
                        fields: {
                            ID_ACTIVIDAD_DS: { editable: false, nullable: true }
                        }
                    }
                }
            });


            var grid = $("#gridConsultaInspeccion").kendoGrid({

                //autoBind: false,
                dataSource: dataSource,
                scrollable: true,
                //pageable: true,
                height: 500,
                columns: [
                    {   
                        title: "<input type='checkbox' class='selectAll' />",
                        width: 80,
                        template: "<input type='checkbox' class='checkbox' />"      
                    },{
                        field: "ID_ACTIVIDAD_DS",
                        width: 90,
                        title: "ID_ACTIVIDAD_DS",
                        hidden: true
                    }, {
                        field: "ID_PLAN_VIGI_ANUAL_DS",
                        width: 90,
                        title: "ID_PLAN_VIGI_ANUAL_DS",
                        hidden: true
                    }, {
                        field: "ID_PLAN_VIGILANCIA_DS",
                        width: 90,
                        title: "ID_PLAN_VIGILANCIA_DS",
                        hidden: true
                    }, {
                        field: "ID_PLAN_VIGILANCIA_DS",
                        width: 90,
                        title: "ID_PLAN_VIGILANCIA_DS",
                        hidden: true
                    }, {
                        field: "ID_PERSONA_JURIDICA",
                        width: 90,
                        title: "ID_PERSONA_JURIDICA",
                        hidden: true
                    }, {
                        field: "ID_GIRO",
                        width: 90,
                        title: "ID_GIRO",
                        hidden: true
                    }, {
                        field: "ID_HABILITACION",
                        width: 90,
                        title: "ID_HABILITACION",
                        hidden: true
                    }, {
                        field: "ID_TIPO_INSPECCION",
                        width: 90,
                        title: "ID_TIPO_INSPECCION",
                        hidden: true
                    }, {
                        field: "ID_TIPO_ACTIVIDAD_DS",
                        width: 90,
                        title: "ID_TIPO_ACTIVIDAD_DS",
                        hidden: true
                    }, {
                        field: "DESC_TIPO_INSPECCION",
                        title: "TIPO INSPECCION",
                        flex: 1
                    }, {
                        field: "DESC_TIPO_ACTIVIDAD",
                        title: "TIPO ACTIVIDAD",
                        flex: 1
                    }, {
                        field: "DESC_MES",
                        title: "MES",
                        flex: 1
                    }, {
                        field: "RAZON_SOCIAL",
                        title: "RAZON SOCIAL",
                        flex: 1
                    }, {
                        field: "DESC_GIRO",
                        title: "GIRO",
                        flex: 1
                    }]
            }).data("kendoGrid");

            //bind click event to the checkbox
            grid.table.on("change", ".checkbox", selectRow);
            

            $(".selectAll").click(function () {
                grid.refresh();
                var checkbox = $(this);
                checkAllCheck(checkbox);

            });

            desbloqObject();


        }
    }).fail(function (jqxhr, textStatus, error) {
        var err = textStatus + ', ' + error;
        console.log("Request Failed: " + err);
        desbloqObject();
    });

}

function validDatosAsignacionInspector() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if ($("#X_INSPECTOR").data("kendoComboBox").value() == null || $("#X_INSPECTOR").data("kendoComboBox").value() == "" || $("#X_INSPECTOR option:selected").val().trim().length == 0) {
        flg = false;
        $('[aria-owns="X_INSPECTOR_listbox"]').parents("span").addClass("valError");
        objData.push({ "X_INSPECTOR": [{ ErrorMessage: "Debe seleccionar el inspector" }] })
    }
    if ($("#FECHA_INICIO").data("kendoDatePicker").value() == null) {
        flg = false;
        $("#FECHA_INICIO").parents("span").addClass("valError");
        objData.push({ "FECHA_INICIO": [{ ErrorMessage: "Debe ingresar una fecha valida para la fecha inicio" }] })
    }
    if ($("#FECHA_FIN").data("kendoDatePicker").value() == null) {
        flg = false;
        $("#FECHA_FIN").parents("span").addClass("valError");
        objData.push({ "FECHA_FIN": [{ ErrorMessage: "Debe ingresar una fecha valida para la fecha fin" }] })
    }
    if (flg) {
        $("#divErrorReasignacionInspector").hide();
    }
    else {
        $("#divErrorReasignacionInspector").html('<strong>No se puede grabar</strong><ul id="ulListaErrorReasignacionInspector"></ul>');
        errorAddJS("divErrorReasignacionInspector", "ulListaErrorReasignacionInspector", objData)
    }

    return flg;
}

function checkAllCheck(ele) {
    //console.log(ele);
    var grid = $('#gridConsultaInspeccion').data('kendoGrid');
    grid.table.find("tr")
                .find("td:first input")
                .attr("checked", ele.is(":checked"))
                .trigger("change")
    ;    
}
