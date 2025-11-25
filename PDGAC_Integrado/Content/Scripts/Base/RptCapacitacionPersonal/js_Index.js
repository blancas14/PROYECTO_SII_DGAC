$(document).ready(function () {
    $(window).load(function () {

        $('body').on('click', '.td_nombre', function () {
            $('.table-fixed > tbody  > tr').each(function () {
                $(this).css("background-color", "");
                $(this).css("border", "");

            });
            $(this).closest('tr').css("background-color", "#E9F7EF");
            $(this).closest('tr').css("border", "2px solid #65C290");
        });

        $("#l_T_Mae_Curso_Id_rpt_1").kendoMultiSelect({
            placeholder: "[SELECCIONE]",
            dataTextField: "text",
            dataValueField: "value",
            filter: "contains",
            autoClose: false,
            height: 400,
            change: function (e) {

                $("#div_Report1").html('');

                var cmb = this;
                if (cmb.selectedIndex < 0) {
                    cmb.value('');
                }
            }
        });
    });

        $("#l_T_Genm_Coordinacion_Tecnica_Id_rpt_1").css("width", "100%").kendoComboBox({
            placeholder: "[SELECCIONE]",
            dataTextField: "text",
            dataValueField: "value",
            filter: "contains",
            change: function () {

                $("#div_Report1").html('');

                var cmb = this;
                if (cmb.selectedIndex < 0) {
                    cmb.value('');
                } 
            }
        });

        $("#l_T_Mae_Mes_Id_rpt_1").css("width", "100%").kendoComboBox({
            placeholder: "[SELECCIONE]",
            dataTextField: "text",
            dataValueField: "value",
            filter: "contains",
            change: function () {

                $("#div_Report1").html('');

                var cmb = this;
                if (cmb.selectedIndex < 0) {
                    cmb.value('');
                }
            }
        });

        $("#l_T_Mae_Ano_Id_rpt_1").kendoMultiSelect({
            placeholder: "[SELECCIONE]",
            dataTextField: "text",
            dataValueField: "value",
            filter: "contains",
            change: function (e) {

                $("#div_Report1").html('');

                var cmb = this;
                if (cmb.selectedIndex < 0) {
                    cmb.value('');
                }
            }
        });

        $("#l_T_Mae_EsferaInstruccion").kendoMultiSelect({
            placeholder: "[SELECCIONE]",
            dataTextField: "text",
            dataValueField: "value",
            filter: "contains",
            change: function (e) {

                $("#div_Report1").html('');

                var cmb = this;
                if (cmb.selectedIndex < 0) {
                    cmb.value('');
                }
            }
        });

        $("#l_T_Mae_Institucion").kendoMultiSelect({
            placeholder: "[SELECCIONE]",
            dataTextField: "text",
            dataValueField: "value",
            filter: "contains",
            change: function (e) {

                $("#div_Report1").html('');

                var cmb = this;
                if (cmb.selectedIndex < 0) {
                    cmb.value('');
                }
            }
        });

        $("#l_T_GenmPais").kendoMultiSelect({
            placeholder: "[SELECCIONE]",
            dataTextField: "text",
            dataValueField: "value",
            filter: "contains",
            change: function (e) {

                $("#div_Report1").html('');

                var cmb = this;
                if (cmb.selectedIndex < 0) {
                    cmb.value('');
                }
            }
        });


        $("#XID_DIRECCION_MTC").css("width", "100%").kendoComboBox({
            dataTextField: "DESCRIPCION",
            dataValueField: "ID_DIRECCION_MTC",
            filter: "contains",
            placeholder:"SELECCIONE",
            change: function () {
                var cmb = this;
                if (cmb.selectedIndex < 0) {
                    cmb.value('');
                } else {

                    $.ajax({
                        dataType: "json",
                        url: "/Trabajador/ComboCoordinacionTecnicas",
                        data: {
                        ID_DIRECCION_MTC: this.value()
                        },
                    success: function (data) {
                        var options = [{
                            ID_COORDINACION_TECNICA: "",
                            DESCRIPCION: ""
                        }];
                        $.each(data.T_GENM_COORDINACION_TECNICAS, function (i, item) {
                            var option = {
                                ID_COORDINACION_TECNICA: item.ID_COORDINACION_TECNICA,
                                DESCRIPCION: item.DESCRIPCION
                            }
                            options.push(option)
                        });
                        var select = $("#XID_COORDINACION_TECNICA").data("kendoComboBox");
                        select.setDataSource(options);
                        select.value([]);

                        }
                    });
                }
            }
        });

        $("#XID_COORDINACION_TECNICA").css("width", "100%").kendoComboBox({
        dataTextField: "DESCRIPCION",
        dataValueField: "ID_COORDINACION_TECNICA",
        filter: "contains",
        placeholder: "SELECCIONE",
        change: function () {
            var cmb = this;
                if (cmb.selectedIndex < 0) {
                    cmb.value('');
                }
            }
        });
        


        $("#btnVisualizarReporte1").click(function () {
            fn_MostrarReporte1();
        });

        $("#btnExportarReporte1").click(function () {
            fn_ExportarExcel1();
        });

        $("#btnLimpiarReporte1").click(function () {
            fn_Limpiar1();
        });


        $("#btnVisualizarReporte2").click(function () {
            fn_MostrarReporte2();
        });

        $("#btnExportarReporte2").click(function () {
            fn_ExportarExcel2();
        });

        $("#btnLimpiarReporte2").click(function () {
            fn_Limpiar2();
        });


});

function ViewLastCap(data) {
    var url = '/ProgramaCapacitacion/DetalleCurso?XID_CAPACITACION_PERSONAL=' + data;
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
};

function fn_MostrarReporte2() {
    $("#div_Report2").html('');

    if (validaReporte2()) {
        $.ajax({
            datatype: 'json',
            url: '/RptCapacitacionPersonal/ControlCapacitacion',
            type: 'POST',
            contentType: "application/json",
            data: JSON.stringify({
                XID_DIRECCION_MTC: $.trim($("#XID_DIRECCION_MTC").data("kendoComboBox").value()),
                XID_COORDINACION_TECNICA: $.trim($("#XID_COORDINACION_TECNICA").data("kendoComboBox").value())
            }),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {

                if (!data.rpta) {
                    bootbox.alert(data.message);
                } else {
                    $("#div_Report2").html(data.Str);
                    $("#div_Report2").show();
                }
                desbloqObject();
            }
        }).fail(function (jqxhr, textStatus, error) {
            var err = textStatus + ', ' + error;
            desbloqObject();
        });
    }

}

function fn_ExportarExcel2() {

    $("#div_Report2").html('');

    if (validaReporte2()) {

        var Dir = $("#XID_DIRECCION_MTC").data("kendoComboBox").value();
        var Coord = $("#XID_COORDINACION_TECNICA").data("kendoComboBox").value();

        var strRuta = "/RptCapacitacionPersonal/ReporteProgramaEspecializacion?"
        strRuta += "XID_DIRECCION_MTC=" + Dir;
        strRuta += "&XID_COORDINACION_TECNICA=" + Coord;

        window.open(strRuta);
    }
}

function fn_Limpiar2() {
    $("#div_Report2").html('');
    $("#divErrorReporte2").html('');
    $("#divErrorReporte2").hide();

    $("#XID_DIRECCION_MTC").data("kendoComboBox").value('');
    var options = [];
    var select = $("#XID_COORDINACION_TECNICA").data("kendoComboBox");
    select.setDataSource(options);
    select.value([]);
}

/***/

function fn_MostrarReporte1() {
    $("#div_Report1").html('');

    if (validaReporte1()) {
        $.ajax({
            datatype: 'json',
            url: '/RptCapacitacionPersonal/PersonalDGAC',
            type: 'POST',
            contentType: "application/json",
            data: JSON.stringify({                
                Id_Nombre: $("#NOMBRES").val(),
                Id_Coordinacion_Tecnica: $.trim($("#l_T_Genm_Coordinacion_Tecnica_Id_rpt_1").data("kendoComboBox").value()),
                Id_Anio: $.trim($("#l_T_Mae_Ano_Id_rpt_1").data("kendoMultiSelect").value().join()),
                Id_Mes: $.trim($("#l_T_Mae_Mes_Id_rpt_1").data("kendoComboBox").value()),
                Id_Curso: $.trim($("#l_T_Mae_Curso_Id_rpt_1").data("kendoMultiSelect").value().join()),

                Id_Esfera: $.trim($("#l_T_Mae_EsferaInstruccion").data("kendoMultiSelect").value().join()),
                Id_Institucion: $.trim($("#l_T_Mae_Institucion").data("kendoMultiSelect").value().join()),
                Id_Pais: $.trim($("#l_T_GenmPais").data("kendoMultiSelect").value().join())

            }),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {

                if (!data.rpta) {
                    bootbox.alert(data.message);
                } else {
                    $("#div_Report1").html(data.Str);
                    $("#div_Report1").show();
                }
                desbloqObject();
            }
        }).fail(function (jqxhr, textStatus, error) {
            var err = textStatus + ', ' + error;
            desbloqObject();
        });
    }

}

function fn_ExportarExcel1() {

    //if (validaReporte6()) {

        var nombre = $("#NOMBRES").val();
        var ct = $("#l_T_Genm_Coordinacion_Tecnica_Id_rpt_1").data("kendoComboBox").value();
        var anio = $.trim($("#l_T_Mae_Ano_Id_rpt_1").data("kendoMultiSelect").value().join());
        var mes = $("#l_T_Mae_Mes_Id_rpt_1").data("kendoComboBox").value();
        var curso = $.trim($("#l_T_Mae_Curso_Id_rpt_1").data("kendoMultiSelect").value().join());

        var Esfera = $.trim($("#l_T_Mae_EsferaInstruccion").data("kendoMultiSelect").value().join());
        var Institucion = $.trim($("#l_T_Mae_Institucion").data("kendoMultiSelect").value().join());
        var Pais = $.trim($("#l_T_GenmPais").data("kendoMultiSelect").value().join());

        var strRuta = "/RptCapacitacionPersonal/ExportToExcelPersonal?"
        strRuta += "Id_Nombre=" + nombre;
        strRuta += "&Id_Coordinacion_Tecnica=" + ct;
        strRuta += "&Id_Anio=" + anio;
        strRuta += "&Id_Mes=" + mes;
        strRuta += "&Id_Curso=" + curso;

        strRuta += "&Id_Esfera=" + Esfera;
        strRuta += "&Id_Institucion=" + Institucion;
        strRuta += "&Id_Pais=" + Pais;

        console.log(strRuta);
        window.open(strRuta);

    //}
}

function fn_Limpiar1() {
    $("#div_Report1").html('');
    $("#divErrorReporte1").html('');
    $("#divErrorReporte1").hide();

    $("#NOMBRES").val('');
    $("#l_T_Genm_Coordinacion_Tecnica_Id_rpt_1").data("kendoComboBox").value('')
    $("#l_T_Mae_Ano_Id_rpt_1").data("kendoMultiSelect").value('')
    $("#l_T_Mae_Mes_Id_rpt_1").data("kendoComboBox").value('')

    $("#l_T_Mae_EsferaInstruccion").data("kendoMultiSelect").value('')
    $("#l_T_Mae_Institucion").data("kendoMultiSelect").value('')
    $("#l_T_GenmPais").data("kendoMultiSelect").value('')

    $("#l_T_Mae_Curso_Id_rpt_1").data("kendoMultiSelect").value('');
}

function validaReporte1() {

    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    var nombre = $("#NOMBRES").val();
    var ct = $("#l_T_Genm_Coordinacion_Tecnica_Id_rpt_1").data("kendoComboBox").value();
    var anio = $("#l_T_Mae_Ano_Id_rpt_1").data("kendoMultiSelect").value();
    var mes = $("#l_T_Mae_Mes_Id_rpt_1").data("kendoComboBox").value();
    var curso = $("#l_T_Mae_Curso_Id_rpt_1").data("kendoMultiSelect").value();

    var Esfera = $("#l_T_Mae_EsferaInstruccion").data("kendoMultiSelect").value();
    var Institucion = $("#l_T_Mae_Institucion").data("kendoMultiSelect").value();
    var Pais = $("#l_T_GenmPais").data("kendoMultiSelect").value();

    if ((nombre.trim() == "") && (ct == null || ct == "") && (anio == null || anio == "") && (mes == null || mes == "") && (curso == null || curso == "") && (Esfera == null || Esfera == "") && (Institucion == null || Institucion == "") && (Pais == null || Pais == "")) {
        flg = false;
    }

    if (flg) {
        $("#divErrorReporte1").hide();
    }
    else {
        $("#divErrorReporte1").removeAttr("style");
        $("#divErrorReporte1").html('<strong>Para visualizar la información del Personal DGAC seleccione al menos un filtro de búsqueda sino descargue toda la información haciendo clic en el botón Exportar</strong>');
        
    }

    return flg;

}


function validaReporte2() {

    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    var Dir = $("#XID_DIRECCION_MTC").data("kendoComboBox").value();
    var Coord = $("#XID_COORDINACION_TECNICA").data("kendoComboBox").value();

    if ((Dir == null || Dir == "") && (Coord == null || Coord == "")) {
        flg = false;
    }

    if (flg) {
        $("#divErrorReporte2").hide();
    }
    else {
        $("#divErrorReporte2").removeAttr("style");
        $("#divErrorReporte2").html('<strong>Debe ingresar todos los datos obligatorios</strong>');
    }

    return flg;

}