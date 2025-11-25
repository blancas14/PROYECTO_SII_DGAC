$(document).ready(function () {
    $("#txtFechaIni").css("width", "100%").kendoDatePicker();
    $("#txtFechaFin").css("width", "100%").kendoDatePicker();

    $("#l_Idx_Area_Restrictiva").kendoMultiSelect({
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function (e) {
            
            if ($("#l_Idx_Area_Restrictiva").data("kendoMultiSelect").value().indexOf("0") >= 0) {
                this.value([0]);

            }


        }
    });

    $("#l_Idx_Situacion_Rai").kendoMultiSelect({
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function (e) {
            
            
            if ($("#l_Idx_Situacion_Rai").data("kendoMultiSelect").value().indexOf("0") >= 0) {
                this.value([0]);

            }

        }
    });

    $("#l_Idx_Estado_Rai").kendoMultiSelect({
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function (e) {
            
            if ($("#l_Idx_Estado_Rai").data("kendoMultiSelect").value().indexOf("0") >= 0) {
                this.value([0]);

            }


        }
    });


    $("#btnBuscar").click(function () {

        if (validDatos()) {
            if (validFecha()) {
                cargarGrid();
            }
        }
    });

    $("#btnDescargar").click(function () {

        
        if (validDatos()) {
            if (validFecha()) {

                var str_fec_ini = $('#txtFechaIni').val();
                var str_fec_fin = $('#txtFechaFin').val();
                var Id_Area = $.trim($("#l_Idx_Area_Restrictiva").data("kendoMultiSelect").value().join());
                var Id_Situacion = $.trim($("#l_Idx_Situacion_Rai").data("kendoMultiSelect").value().join());
                var Id_Estado = $.trim($("#l_Idx_Estado_Rai").data("kendoMultiSelect").value().join());

                var strRuta = ""
                strRuta = "/RptRai/ReporteRai?"
                strRuta += "str_fec_ini=" + str_fec_ini;
                strRuta += "&str_fec_fin=" + str_fec_fin;
                strRuta += "&Id_Area=" + Id_Area;
                strRuta += "&Id_Situacion=" + Id_Situacion;
                strRuta += "&Id_Estado=" + Id_Estado;

                window.open(strRuta);

            }

        }
        
    });


});

function validDatos() {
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
    if ($("#l_Idx_Area_Restrictiva").data("kendoMultiSelect").value() == null || $("#l_Idx_Area_Restrictiva").data("kendoMultiSelect").value() == "") {
        flg = false;
        $('[aria-owns="l_Idx_Area_Restrictiva_taglist l_Idx_Area_Restrictiva_listbox"]').parent("div").addClass("valError");
        objData.push({ "l_Idx_Area_Restrictiva": [{ ErrorMessage: "Debe seleccionar un área restrictiva como mínimo" }] })
    }
    if ($("#l_Idx_Situacion_Rai").data("kendoMultiSelect").value() == null || $("#l_Idx_Situacion_Rai").data("kendoMultiSelect").value() == "") {
        flg = false;
        $('[aria-owns="l_Idx_Situacion_Rai_taglist l_Idx_Situacion_Rai_listbox"]').parent("div").addClass("valError");
        objData.push({ "l_Idx_Situacion_Rai": [{ ErrorMessage: "Debe seleccionar una situación como mínimo" }] })
    }
    if ($("#l_Idx_Estado_Rai").data("kendoMultiSelect").value() == null || $("#l_Idx_Estado_Rai").data("kendoMultiSelect").value() == "") {
        flg = false;
        $('[aria-owns="l_Idx_Estado_Rai_taglist l_Idx_Estado_Rai_listbox"]').parent("div").addClass("valError");
        objData.push({ "l_Idx_Estado_Rai": [{ ErrorMessage: "Debe seleccionar un estado como mínimo" }] })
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