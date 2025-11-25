var contDepartamento = 0;
var contProvincia = 0;

$(document).ready(function () {

    $("#CANT_INSPECCION_AVSEC").val("1");

    $("#XID_MES_AVSEC").kendoComboBox({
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
        
    $("#XID_TINSPECCION_AVSEC").kendoMultiSelect({
        dataTextField: "text",
        dataValueField: "value",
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

    $("#btnGuardarInspeccionProgramadaAvsec").click(function () {
        if (validRegistroInspección()) {

            var XID_MES = $("#XID_MES_AVSEC").val();
            var XID_TIPO_INSPECCION = $("#XID_TINSPECCION_AVSEC").val();
            var CANT_INSPECCION = $("#CANT_INSPECCION_AVSEC").val();
            var X_PERSONA_JURIDICA = $("#XID_PERSONA_JURIDICA").val();
            var XID_PLAN_VIGILANCIA_DS = $("#XID_PLAN_VIGILANCIA_DS").val();
            var XCIUDAD = $("#XCIUDAD").val();
            
            console.log(XID_PLAN_VIGILANCIA_DS);

            $.ajax({
                datatype: 'json',
                contentType: "application/json",
                url: '/PlanVigilanciaAnualAvsec/RegistroInspeccionCoordinadorAnualavsec?XID_MES=' + XID_MES + '&XINSPECCION=' + XID_TIPO_INSPECCION + '&CANT_INSPECCION=' + CANT_INSPECCION + '&X_PERSONA_JURIDICA=' + X_PERSONA_JURIDICA + '&XID_PLAN_VIGILANCIA_DS=' + XID_PLAN_VIGILANCIA_DS + '&XCIUDAD=' + XCIUDAD,
                type: 'POST',
                beforeSend: function () {

                    bloquoteModal();
                },
                success: function (data) {
                    console.log(data);
                    desbloqModal();
                    if (!data.rpta) {
                        errorAddModelo("divErrorAvsec", "ulListaErrorAvsec", data.errores);
                    } else {
                        $("#btnFiltroPlanVigilanciaAnual").click();
                        try {
                            $('#gridFiltroListaInspeccionMes').data('kendoGrid').dataSource.read();
                            $('#gridFiltroListaInspeccionMes').data('kendoGrid').refresh();
                        } catch (e) { }
                        modalClose("");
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

    if ($("#XID_MES_AVSEC").val() == null || $("#XID_MES_AVSEC").val() == "") {
        flg = false;
        $('[aria-owns="XID_MES_listbox"]').parents("span").addClass("valError");
        objData.push({ "XID_MES": [{ ErrorMessage: "Debe seleccionar el mes" }] })
    }

    if ($("#CANT_INSPECCION_AVSEC").val() == null || $("#CANT_INSPECCION_AVSEC").val() == "") {
        flg = false;
        $('[aria-owns="CANT_INSPECCION_AVSEC"]').parents("span").addClass("valError");
        objData.push({ "CANT_INSPECCION_AVSEC": [{ ErrorMessage: "Debe ingresar una cantidad" }] })
    }

    if ($("#CANT_INSPECCION_AVSEC").val() != null || $("#CANT_INSPECCION_AVSEC").val() != "") {
        if (parseInt($("#CANT_INSPECCION_AVSEC").val()) <= 0) {
            flg = false;
            $('[aria-owns="CANT_INSPECCION_AVSEC"]').parents("span").addClass("valError");
            objData.push({ "CANT_INSPECCION_AVSEC": [{ ErrorMessage: "Debe ingresar una Cantidad Mayor a cero" }] })
        }
    }

    if ($("#XID_TINSPECCION_AVSEC").val() == null || $("#XID_TINSPECCION_AVSEC").val() == "") {
        flg = false;
        $('[aria-owns="XID_TINSPECCION_AVSEC_listbox"]').parents("span").addClass("valError");
        objData.push({ "XID_TINSPECCION_AVSEC": [{ ErrorMessage: "Debe seleccionar el tipo de inspección" }] })
    }

    console.log($("#XID_TINSPECCION_AVSEC").val());

    if (flg) {
        $("#divErrorAvsec").hide();
    }
    else {
        errorAddJS("divErrorAvsec", "ulListaErrorAvsec", objData)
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
