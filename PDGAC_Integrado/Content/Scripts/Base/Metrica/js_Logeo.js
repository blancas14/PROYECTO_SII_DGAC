$(document).ready(function () {

    $("#txtFechaIni").css("width", "100%").kendoDatePicker({
        change: function (e) {
            $("#gridGrafico").html("");
        }
    });

    $("#txtFechaFin").css("width", "100%").kendoDatePicker({
        change: function (e) {
            $("#gridGrafico").html("");
        }
    });

    $("#periodo").css("width", "100%").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            $("#gridGrafico").html("");
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
        }
    });

    $("#l_Id_Usuarios").kendoMultiSelect({
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function (e) {
            $("#gridGrafico").html("");
            if ($("#l_Id_Usuarios").data("kendoMultiSelect").value().indexOf(0) >= 0) {
                this.value([0]);
            }
        },
    });

    $("#chkDatosAdicional").click(function () {
        $("#gridGrafico").html("");
        valCheckDatos($("#chkDatosAdicional").is(':checked'));
    });

    $("#chkFlgUsuario").click(function () {
        $("#gridGrafico").html("");
        valCheckUsuario($("#chkFlgUsuario").is(':checked'));
    });

    $("#btnGenerarGrafico").click(function () {
        if (validaGrafico()) {
            if (validFecha()) {
                fn_Generar_Grafico();
            }
        }        
    });

    fn_Disabled();

});

function fn_Generar_Grafico() {

        $.ajax({
            datatype: 'json',
            url: '/Metrica/GetGrafico',
            type: 'POST',
            contentType: "application/json",
            data: JSON.stringify({
                str_fec_ini: $('#txtFechaIni').val(),
                str_fec_fin: $('#txtFechaFin').val(),
                periodo: $("#periodo").data("kendoComboBox").value(),
                chk_DatosAdicional: $('#chkDatosAdicional').is(':checked') == true ? true : false,
                chk_FlgUsuario: $('#chkFlgUsuario').is(':checked') == true ? true : false,
                Id_Usuario: $.trim($("#l_Id_Usuarios").data("kendoMultiSelect").value().join())
            }),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {

                if (!data.rpta) {
                    bootbox.alert(data.message);
                } else {
                    var dataMetrica = data.l_Genm_Metrica;
                    /*
                    console.log(dataMetrica);
                    console.log(data.periodos);*/
                    gridMetrica(dataMetrica, data.periodos);
                    //$("#btnExport").show();
                }
                desbloqObject();
            }
        }).fail(function (jqxhr, textStatus, error) {
            var err = textStatus + ', ' + error;
            desbloqObject();
        });
}

function validaGrafico() {
        $(".valError").removeClass("valError");
        var objData = [];
        var flg = true;

        if ($("#txtFechaIni").data("kendoDatePicker").value() == null) {
            flg = false;
            $("#txtFechaIni").parents("span").addClass("valError");
            objData.push({ "txtFechaIni": [{ ErrorMessage: "Debe ingresar una fecha inicio valida" }] })
        }
        if ($("#txtFechaFin").data("kendoDatePicker").value() == null) {
            flg = false;
            $("#txtFechaFin").parents("span").addClass("valError");
            objData.push({ "txtFechaFin": [{ ErrorMessage: "Debe ingresar una fecha fin valida" }] })
        }
        if ($("#periodo").data("kendoComboBox").value() == null || $("#periodo").data("kendoComboBox").value() == "") {
            flg = false;
            $('[aria-owns="periodo_listbox"]').parents("span").addClass("valError");
            objData.push({ "periodo": [{ ErrorMessage: "Debe seleccionar el periodo" }] })
        }

        if (flg) {
            $("#divError").hide();
        }
        else {
            $("#divError").html('<strong>No se puede grabar</strong><ul id="ulListaError"></ul>');
            errorAddJS("divError", "ulListaError", objData)
        }

        return flg;
}

function validFecha() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if ($("#txtFechaIni").data("kendoDatePicker").value() > $("#txtFechaFin").data("kendoDatePicker").value()) {
        flg = false;
        $("#txtFechaFin").parents("span").addClass("valError");
        objData.push({ "txtFechaFin": [{ ErrorMessage: "La Fecha Fin no dene ser menor que la Fecha Inicio" }] })
    }

    if (flg) {
        $("#divError").hide();
    }
    else {
        $("#divError").html('<strong>No se puede grabar</strong><ul id="ulListaError"></ul>');
        errorAddJS("divError", "ulListaError", objData)
    }

    return flg;
}

function gridMetrica(dataMetrica, periodos) {
    //console.log(periodos);

    $("#gridGrafico").html("");
    /*
    $("#gridGrafico").kendoChart({        
        title: {
            text: "ÍNDICE DE CUMPLIMIENTO - " + text_giro,
            color: "#000000"
        },
        legend: {
            position: "bottom"
        },
        dataSource: {
            data: dataCumplimiento,
            group: {
                field: "RAZON_SOCIAL"
            },
            sort: {
                field: "DES_ANO",
                dir: "asc"
            }
        },
        series: [{
            type: "line",
            field: "INDICE_CUMPLE",
            categoryField: "DES_ANO"
        }],
        tooltip: {
            visible: true,
            template: "${category}  - ${dataItem.RAZON_SOCIAL} - ${value}"
        }
    });

    $("#gridGrafico").kendoChart({
        dataSource: {
            data: dataMetrica
        },
        title: {
            align: "left",
            text: "Comments per day"
        },
        legend: {
            visible: false
        },
        seriesDefaults: {
            type: "column",
            labels: {
                visible: true,
                background: "transparent"
            }
        },
        series: [{
            field: "ID_MES",
            colorField: "userColor"
        }],
        valueAxis: {
            max: 28,
            majorGridLines: {
                visible: false
            },
            visible: false
        },
        categoryAxis: {
            field: "DIA_MES",            
            majorGridLines: {
                visible: false
            },
            line: {
                visible: false
            },
            labels: {
                padding: { top: 5 }
            }
        }
    });
    */
    $("#gridGrafico").kendoChart({
        dataSource: {
            data: dataMetrica,            
            schema: {
                model: {
                    fields: {
                        VALOR: { type: "number" },
                        XFECHA_INGRESO: { type: "date", /*format: 'yyyy-MM-dd'*/ }
                    }
                }
            }
        },
        series: [{
            type: "column",
            aggregate: "count",
            field: "VALOR",
            categoryField: "XFECHA_INGRESO",
            labels: {
                visible: true,
                background: "transparent"
            }
        }],
        categoryAxis: {
            baseUnit: periodos,
            majorGridLines: {
                visible: false
            }
        },
        valueAxis: {
            line: {
                visible: false
            }
        }
    });


}

function valCheckUsuario(flag) {
    
    $.ajax({
        datatype: 'json',
        url: '/Metrica/GetUsuariLogeo',
        type: 'POST',
        contentType: "application/json",
        data: JSON.stringify({
            str_fec_ini: $('#txtFechaIni').val(),
            str_fec_fin: $('#txtFechaFin').val(),
            chk_FlgUsuario: flag
        }),
        beforeSend: function () {
            bloquoteObject();
        },
        success: function (data) {

            if (!data.rpta) {
                bootbox.alert(data.message);
            } else {
                                
                var l_Genm_Usuario = data.l_Genm_Usuario;
                var cant = l_Genm_Usuario.length;

                var lObjetoUser = [];
                var multiselectUser = $("#l_Id_Usuarios").data("kendoMultiSelect");
                multiselectUser.setDataSource(lObjetoUser);
                multiselectUser.value([]);

                if (cant > 0) {

                    lObjetoUser.push({
                        value: 0,
                        text: "TODOS"
                    });
                    $.each(l_Genm_Usuario, function (index, value) {
                        var Objeto = {
                            value: value.ID_USUARIO,
                            text: value.LOGIN
                        }
                        lObjetoUser.push(Objeto);
                    });

                    multiselect = $("#l_Id_Usuarios").data("kendoMultiSelect");
                    multiselect.setDataSource(lObjetoUser);
                    multiselect.value([]);
                    
                }

            }
            desbloqObject();
        }
    }).fail(function (jqxhr, textStatus, error) {
        var err = textStatus + ', ' + error;
        desbloqObject();
    });

}

function valCheckDatos(flag) {

    if (flag) {
        $("#l_Id_Usuarios").data("kendoMultiSelect").enable(true);
        $("#chkFlgUsuario").toggleEnable();
    }
    else
    {
        $("#l_Id_Usuarios").data("kendoMultiSelect").enable(false);
        $("#chkFlgUsuario").toggleDisable();
    }

}

function fn_Disabled() {    
    $("#l_Id_Usuarios").data("kendoMultiSelect").enable(false);
    $("#chkFlgUsuario").toggleDisable();
}