var contDepartamento = 0;
var contProvincia = 0;

$(document).ready(function () {


    $("#CANT_INSPECCION").val("1");

    $("#XID_MES").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
        },
    });

    $("#giroInspeccionMasivo").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "DESCRIPCION",
        dataValueField: "XGIRO",
        filter: "contains",
        change: function () {
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            } else {
                if (this.value() && this.value().trim().length > 0) {
                    var url = "/PlanVigilanciaAnualAvsec/ComboTipoInspeccionMasivo?XGIRO=" + this.value();
                    $.getJSON(url, function (data) {

                        //$("#FLG_RESULT_INSPECCION_BASE").val(data.flg_result);
                        //if (data.flg_result) {
                        console.log(data.T_MAE_TIPO_INSPECCION);
                  
                        var tipoinspeccion = [];
                        multiselect = $("#XID_TIPO_INSPECCION").data("kendoMultiSelect");
                        multiselect.setDataSource(tipoinspeccion);
                        multiselect.value([]);


                        
                        var tipoinspeccion = [];
                        $.each(data.T_MAE_TIPO_INSPECCION, function (i, item) {
                            tipoinspeccion.push({
                                XTIPOINSPECCION: item.XTIPOINSPECCION,
                                DESCRIPCION: item.DESCRIPCION
                            });
                        });
                        var multiselect = $("#XID_TIPO_INSPECCION").data("kendoMultiSelect");
                        multiselect.setDataSource(tipoinspeccion);
                        multiselect.value([]);
                         

                    });
                } else {
                    var tipoinspeccion = [];
                    multiselect = $("#XID_TIPO_INSPECCION").data("kendoMultiSelect");
                    multiselect.setDataSource(tipoinspeccion);
                    multiselect.value([]);
                }
            }
        },
    });

    $("#XID_ESTADO_PLAN_VIGI_ANUALDS").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
        },
    });

    $("#XID_TIPO_INSPECCION").kendoMultiSelect({
        dataTextField: "DESCRIPCION",
        dataValueField: "XTIPOINSPECCION",
        filter: "contains",
        change: function () {
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
        }
    });

    $("#XID_TIPO_LUGAR_DS").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        select: onSelectTipoLugar,
        filter: "contains",
        change: function () {
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
            else {
                if ($.trim($("#XID_TIPO_LUGAR_DS").data("kendoComboBox").value()) != "" && $("#XID_TIPO_LUGAR_DS").data("kendoComboBox").value() != null) {
                    changeTipoLugar($.trim($("#XID_TIPO_LUGAR_DS").data("kendoComboBox").value()));
                }
            }
        },
    });

    $("#XAERODROMO").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
        },
    });

    $("#XHELIPUERTO").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
        },
    });

    $("#XDEPARTAMENTO").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        select: onSelectDepartamento,
        change: function () {
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
            else {
                if ($.trim($("#XDEPARTAMENTO").data("kendoComboBox").value()) != "" && $("#XDEPARTAMENTO").data("kendoComboBox").value() != null) {
                    if (contDepartamento == 0) {
                        contDepartamento++;
                        loadProvincia($.trim($("#XDEPARTAMENTO").data("kendoComboBox").value()));
                    }
                }
            }
        },
    });

    $("#XPROVINCIA").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        select: onSelectProvincia,
        change: function () {
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
            else {
                if ($.trim($("#XPROVINCIA").data("kendoComboBox").value()) != "" && $("#XPROVINCIA").data("kendoComboBox").value() != null) {
                    loadDistrito($.trim($("#XPROVINCIA").data("kendoComboBox").value()));
                }
            }
        },
    });

    $("#XID_DISTRITO").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
            else {

            }
        },
    });

    $("#btnGuardarInspeccionProgramada").click(function () {
        if (validRegistroInspección()) {
            
            var  XID_MES= $("#XID_MES").data("kendoComboBox").value();
            var XID_TIPO_INSPECCION = $("#XID_TIPO_INSPECCION").val();
            var CANT_INSPECCION=$("#CANT_INSPECCION").val();
            var X_PERSONA_JURIDICA = $("#XPERSONAJURIDICA").val();
            var XID_PLAN_VIGILANCIA_DS = $("#XID_PLAN_VIGILANCIA_DS").val();
            var XCIUDAD = $("#XCIUDAD").val();
            
            console.log(XCIUDAD);
            console.log(XID_TIPO_INSPECCION);
          
            
            $.ajax({
                datatype: 'json',
                contentType: "application/json",
                url: '/PlanVigilanciaAnualAvsec/RegistroInspeccionCoordinadorAnual?XID_MES=' + XID_MES + '&XINSPECCION=' + XID_TIPO_INSPECCION + '&CANT_INSPECCION=' + CANT_INSPECCION + '&X_PERSONA_JURIDICA=' + X_PERSONA_JURIDICA + '&XID_PLAN_VIGILANCIA_DS=' + XID_PLAN_VIGILANCIA_DS + '&XCIUDAD=' + XCIUDAD,
                type: 'POST',
                beforeSend: function () {
                    
                    bloquoteModal();
                },
                success: function (data) {
                    console.log(data);
                    desbloqModal();
                    if (!data.rpta) {
                        errorAddModelo("divError", "ulListaError", data.errores);
                    } else {
                        $("#btnFiltroPlanVigilanciaAnual").click();
                        try {
                            $('#gridConsultaBandejaEmpresa').data('kendoGrid').dataSource.read();
                            $('#gridConsultaBandejaEmpresa').data('kendoGrid').refresh();
                        } catch (e) { }
                        modalClose2("");
                    }
                }
            }).fail(function (jqxhr, textStatus, error) {
                var err = textStatus + ', ' + error;
                console.log("Request Failed: " + err);
            });
            
        }
        
    });
});

function validRegistroInspección() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

        
    if ($("#XID_MES").data("kendoComboBox").value() == null || $("#XID_MES").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="XID_MES_listbox"]').parents("span").addClass("valError");
        objData.push({ "XID_MES": [{ ErrorMessage: "Debe seleccionar el mes" }] })
    }
    if ($("#CANT_INSPECCION").val() == null || $("#CANT_INSPECCION").val() == "") {
        flg = false;
        $('[aria-owns="CANT_INSPECCION"]').parents("span").addClass("valError");
        objData.push({ "CANT_INSPECCION": [{ ErrorMessage: "Debe ingresar una cantidad" }] })
    }

    if ($("#CANT_INSPECCION").val() != null || $("#CANT_INSPECCION").val() != "") {
        if (parseInt($("#CANT_INSPECCION").val()) <= 0) {
            flg = false;
            $('[aria-owns="CANT_INSPECCION"]').parents("span").addClass("valError");
            objData.push({ "CANT_INSPECCION": [{ ErrorMessage: "Debe ingresar una Cantidad Mayor a cero" }] })
        }
    }

    if ($("#XID_TIPO_INSPECCION").data("kendoMultiSelect").value() == null || $("#XID_TIPO_INSPECCION").data("kendoMultiSelect").value() == "") {
        flg = false;
        $('[aria-owns="XID_TIPO_INSPECCION_taglist XID_TIPO_INSPECCION_listbox"]').parent("div").addClass("valError");
        objData.push({ "XID_TIPO_INSPECCION": [{ ErrorMessage: "Debe seleccionar el tipo de inspección" }] })
    }
       

    if (flg) {
        $("#divError").hide();
    }
    else {
        errorAddJS("divError", "ulListaError", objData)
    }
    return flg;
}


function GetValorTipoLugar(valor) {
    var dato = "";
    if ($("#ValAerodromo").val() == valor) {
        dato = $("#XAERODROMO").data("kendoComboBox").value()
    }
    if ($("#ValHelipuerto").val() == valor) {
        dato = $("#XHELIPUERTO").data("kendoComboBox").value()
    }
    
    return dato;
}
function changeTipoLugar(valor) {
    $(".cbTipoLugar").hide();
    if ($("#ValAerodromo").val() == valor) {
        $("#DivAerodromo").show();
    }
    if ($("#ValHelipuerto").val() == valor) {
        $("#DivHelipuerto").show();
    }
    if ($("#ValUbigeo").val() == valor) {
        $("#DivUbigeo").show();
    }
}
function loadProvincia(valor) {
    $.ajax({
        datatype: 'json',
        url: '/PlanVigilanciaAnualAvsec/CargarProvincia?Index=' + valor,
        contentType: "application/json",
        beforeSend: function () {
            bloquoteObject();
        },
        success: function (data) {
            var l_Provincia = data.l_Provincia

            var lObjeto = [];
            lObjeto.push({
                value: "",
                text: "[SELECCIONE]"
            });
            $.each(l_Provincia, function (index, value) {
                var Objeto = {
                    value: value.XPROVINCIA,
                    text: value.DESCRIPCION
                }
                lObjeto.push(Objeto);
            });
            
            $("#XPROVINCIA").data("kendoComboBox").value("");
            $("#XPROVINCIA").data("kendoComboBox").text("");

            $("#XID_DISTRITO").data("kendoComboBox").value("");
            $("#XID_DISTRITO").data("kendoComboBox").text("");
            
            var combo = $("#XPROVINCIA").data("kendoComboBox");
            combo.setDataSource(lObjeto);
            
            var combo1 = $("#XID_DISTRITO").data("kendoComboBox");
            combo1.enable(false);
            
            contDepartamento = 0;
            desbloqObject();
        }
    }).fail(function (jqxhr, textStatus, error) {
        var err = textStatus + ', ' + error;
        desbloqObject();
    });
}
function loadDistrito(valor) {
    $.ajax({
        datatype: 'json',
        url: '/PlanVigilanciaAnualAvsec/CargarDistrito?Index=' + valor,
        contentType: "application/json",
        beforeSend: function () {
            bloquoteObject();
        },
        success: function (data) {
            var l_Distrito = data.l_Distrito

            var lObjeto = [];
            lObjeto.push({
                value: "",
                text: "[SELECCIONE]"
            });
            $.each(l_Distrito, function (index, value) {
                var Objeto = {
                    value: value.XDISTRITO,
                    text: value.DESCRIPCION
                }
                lObjeto.push(Objeto);
            });
            var combo = $("#XID_DISTRITO").data("kendoComboBox");
            combo.setDataSource(lObjeto);
            combo.enable(true);
            desbloqObject();
        }
    }).fail(function (jqxhr, textStatus, error) {
        var err = textStatus + ', ' + error;
        desbloqObject();
    });
}
function onSelectTipoLugar(e) {
    var dataItem = this.dataItem(e.item);
    if (dataItem.value != "" && dataItem.value != null) {
        changeTipoLugar(dataItem.value);
    }
}
function onSelectDepartamento(e) {
    if (contDepartamento == 0) {
        var dataItem = this.dataItem(e.item);
        if (dataItem.value != "" && dataItem.value != null) {
            contDepartamento++;
            loadProvincia(dataItem.value);
        }
    }
}
function onSelectProvincia(e) {
    var dataItem = this.dataItem(e.item);
    if (dataItem.value != "" && dataItem.value != null) {
        loadDistrito(dataItem.value);
    }
}
