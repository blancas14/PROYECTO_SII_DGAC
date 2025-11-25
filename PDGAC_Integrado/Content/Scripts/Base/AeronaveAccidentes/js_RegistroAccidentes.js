$(document).ready(function () {

    //$("#div_ubigeo").hide();

    EvaluaPais()

    ValidaCampos();
    SuprimeCerosRight();
    RealizaCalculo();
    RealizaCalculo2();

    EvaluaDatos();

});

$(function () {

    $("#FEC_INFORME").css("width", "100%").kendoDatePicker();
    $("#FEC_INFORME").kendoMaskedTextBox({
        mask: "00/00/0000"
    });


    $("#FEC_FINAL").css("width", "100%").kendoDatePicker();
    $("#FEC_FINAL").kendoMaskedTextBox({
        mask: "00/00/0000"
    });

    $("#FEC_ACCIDENTE").css("width", "100%").kendoDatePicker();
    $("#FEC_ACCIDENTE").kendoMaskedTextBox({
        mask: "00/00/0000"
    });

    $('.clockpicker').clockpicker();


    $("#XDEPARTAMENTO").css("width", "100%").kendoComboBox({
        dataTextField: "DESCRIPCION",
        dataValueField: "XDEPARTAMENTO",
        filter: "contains",
        change: function () {

            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }

            var options = [{
                XDISTRITO: "",
                DESCRIPCION: ""
            }];
            var select = $("#XDISTRITO").data("kendoComboBox");
            select.setDataSource(options);
            select.value([]);
        },
        select: function (e) {
            var dataItem = this.dataItem(e.item.index());

            //LISTAMOS LAS PROVINCIAS
            $.ajax({
                dataType: "json",
                url: "/InfraccionAereo/ListarProvincia",
                data: {
                    XDEPARTAMENTO: dataItem.XDEPARTAMENTO
                },
                success: function (data) {
                    var options = [{
                        XPROVINCIA: "",
                        DESCRIPCION: ""
                    }];
                    $.each(data, function (i, item) {
                        var option = {
                            XPROVINCIA: item.XPROVINCIA,
                            DESCRIPCION: item.DESCRIPCION
                        }
                        options.push(option)
                    });

                    var select = $("#XPROVINCIA").data("kendoComboBox");
                    select.setDataSource(options);
                    select.value([]);
                }
            });
           
        }
    });


    $("#XPROVINCIA").css("width", "100%").kendoComboBox({
        dataTextField: "DESCRIPCION",
        dataValueField: "XPROVINCIA",
        filter: "contains",
        change: function () {
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
        },
        select: function (e) {
            var dataItem = this.dataItem(e.item.index());
            $.ajax({
                dataType: "json",
                url: "/InfraccionAereo/ListarDistrito",
                data: {
                    XPROVINCIA: dataItem.XPROVINCIA
                },
                success: function (data) {
                    var options = [{
                        XDISTRITO: "",
                        DESCRIPCION: ""
                    }];
                    $.each(data, function (i, item) {
                        var option = {
                            XDISTRITO: item.XDISTRITO,
                            DESCRIPCION: item.DESCRIPCION
                        }
                        options.push(option)
                    });

                    var select = $("#XDISTRITO").data("kendoComboBox");
                    select.setDataSource(options);
                    select.value([]);
                }
            });
        }
    });

    $("#XDISTRITO").css("width", "100%").kendoComboBox({
        dataTextField: "DESCRIPCION",
        dataValueField: "XDISTRITO",
        filter: "contains",
        change: function () {
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
        }
    });




    $("#XPAIS").css("width", "100%").kendoComboBox({
        dataTextField: "DESCRIPCION",
        dataValueField: "XPAIS",
        filter: "contains",
        change: function () {
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
        },
        select: function (e) {
            var dataItem = this.dataItem(e.item.index());
            $.ajax({
                dataType: "json",
                url: "/AeronaveAccidentes/ViewPais",
                data: {
                    XPAIS: dataItem.XPAIS
                },
                success: function (data) {
                    console.log(data);

                    if (data.rpta) {
                        $("#div_ubigeo").show();
                    }
                    else {
                        $("#div_ubigeo").hide();
                    }

                    $("#XDEPARTAMENTO").data("kendoComboBox").value('')
                    $("#XPROVINCIA").data("kendoComboBox").value('')
                    $("#XDISTRITO").data("kendoComboBox").value('')
                }
            });
        }
    });


    $("#XID_TIPO_ACCIDENTE").css("width", "100%").kendoComboBox({
        dataTextField: "DESC_ACCIDENTE",
        dataValueField: "XID_TIPO_ACCIDENTE",
        filter: "contains",
        change: function () {
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
        }
    });

    $("#XID_INSPECTOR_PA_1").css("width", "100%").kendoComboBox({
        dataTextField: "DESC_INSPECTOR",
        dataValueField: "XID_INSPECTOR_PA",
        filter: "contains",
        change: function () {
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
        }
    });

    $("#XID_INSPECTOR_PA_2").css("width", "100%").kendoComboBox({
        dataTextField: "DESC_INSPECTOR",
        dataValueField: "XID_INSPECTOR_PA",
        filter: "contains",
        change: function () {
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
        }
    });



    $("#XID_INSPECTOR_PAM_1").css("width", "100%").kendoComboBox({
        dataTextField: "DESC_INSPECTOR",
        dataValueField: "XID_INSPECTOR_PA",
        filter: "contains",
        change: function () {
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
        }
    });

    $("#XID_INSPECTOR_PAM_2").css("width", "100%").kendoComboBox({
        dataTextField: "DESC_INSPECTOR",
        dataValueField: "XID_INSPECTOR_PA",
        filter: "contains",
        change: function () {
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
        }
    });





    $("#ID_TIPO_DANIO").css("width", "100%").kendoComboBox({
        dataTextField: "DESC_DANIO",
        dataValueField: "ID_TIPO_DANIO",
        filter: "contains",
        change: function () {
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
        }
    });

    $("#XLUGARTRAMO").css("width", "100%").kendoComboBox({
        dataTextField: "DESCRIPCION",
        dataValueField: "XLUGARTRAMO",
        filter: "contains",
        change: function () {
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
        }
    });


    $("#MUERTOS_TRIP").keyup(function () {
        ValidaCampos();
        SuprimeCerosRight();
        RealizaCalculo();
    });
    $("#MUERTOS_TOT").keyup(function () {
        ValidaCampos();
        SuprimeCerosRight();
        RealizaCalculo();
    });
    
    $("#GRAVES_TRIP").keyup(function () {
        ValidaCampos();
        SuprimeCerosRight();
        RealizaCalculo();
    });
    $("#GRAVES_TOT").keyup(function () {
        ValidaCampos();
        SuprimeCerosRight();
        RealizaCalculo();
    });

    $("#LEVES_TRIP").keyup(function () {
        ValidaCampos();
        SuprimeCerosRight();
        RealizaCalculo();
    });
    $("#LEVES_TOT").keyup(function () {
        ValidaCampos();
        SuprimeCerosRight();
        RealizaCalculo();
    });

    $("#CANT_TRIP").keyup(function () {
        ValidaCampos();
        SuprimeCerosRight();
        RealizaCalculo2();
    });
    $("#CANT_PASJ").keyup(function () {
        ValidaCampos();
        SuprimeCerosRight();
        RealizaCalculo2();
    });



    $("#btnRegistrarAccidente").click(function () {
        if (ValidaDatosRegistroAccidente()) {

            var T_GEND_ACCIDENTES_AEREO_PA = {
                ID_ACCIDENTE_AEREO_PA: 0,
                XID_AERONAVE_PA: $.trim($("#XID_AERONAVE_PA").val()),
                CONTREGISTRO: $.trim($("#CONTREGISTRO").val()),
                CORRE: $.trim($("#CORRE").val()),
                FEC_INFORME: $("#FEC_INFORME").val(),
                DESC_INFORME: $("#DESC_INFORME").val(),
                FEC_FINAL: $("#FEC_FINAL").val(),
                DESC_INFINAL: $("#DESC_INFINAL").val(),
                XID_TIPO_ACCIDENTE: $("#XID_TIPO_ACCIDENTE").val(),
                FEC_ACCIDENTE: $("#FEC_ACCIDENTE").val(),
                HORA_ACCIDENTE: $("#HORA_ACCIDENTE").val(),
                XPAIS: $("#XPAIS").val(),
                XDISTRITO: $.trim($("#XDISTRITO").val()),
                XID_LUGAR_TRAMO: $("#XLUGARTRAMO").val(),
                NOM_PILOTO: $("#NOM_PILOTO").val(),
                NOM_COPILOTO: $("#NOM_COPILOTO").val(),
                XID_INSPECTOR1: $("#XID_INSPECTOR_PA_1").val(),
                XID_INSPECTOR_2: $("#XID_INSPECTOR_PA_2").val(),
                ID_TIPO_DANIO: $("#ID_TIPO_DANIO").val(),
                ID_TIPO_DANIO: $("#ID_TIPO_DANIO").val(),
                MUERTOS_TRIP: $("#MUERTOS_TRIP").val(),
                MUERTOS_TOT: $("#MUERTOS_TOT").val(),
                GRAVES_TRIP: $("#GRAVES_TRIP").val(),
                GRAVES_TOT: $("#GRAVES_TOT").val(),
                LEVES_TRIP: $("#LEVES_TRIP").val(),
                LEVES_TOT: $("#LEVES_TOT").val(),
                CANT_TRIP: $("#CANT_TRIP").val(),
                CANT_PASJ: $("#CANT_PASJ").val(),
                XID_ACCIDENTE_AEREO_PA: $.trim($("#XID_ACCIDENTE_AEREO_PA").val()),
                FLG_ESTADO: true,

                XID_INSPECTOR_PA_1: $("#XID_INSPECTOR_PAM_1").val(),
                XID_INSPECTOR_PA_2: $("#XID_INSPECTOR_PAM_2").val()


            }

            console.log(T_GEND_ACCIDENTES_AEREO_PA);

            
            $.ajax({
                datatype: 'json',
                contentType: "application/json",
                url: '/AeronaveAccidentes/SaveAccidente',
                type: 'POST',
                data: JSON.stringify({ objAcidentesAereo: T_GEND_ACCIDENTES_AEREO_PA }),
                beforeSend: function () {
                    bloquoteObject();
                },
                success: function (data) {

                    console.log(data);
                    if (!data.rpta) {
                        errorAddModelo("divErrorRegistraAccidente", "ulListaRegistraAccidente", data.errores);
                    } else {
                        console.log('oculta');
                        $('#contenedor2').modal('hide');
                        cargarGridListaAccidente();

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


function EvaluaPais()
{
    var XPAIS = $("#XPAIS").val();

    if (XPAIS.length > 0)
    {
        $.ajax({
            dataType: "json",
            url: "/AeronaveAccidentes/ViewPais",
            data: {
                XPAIS: XPAIS
            },
            success: function (data) {
                console.log(data);

                if (data.rpta) {
                    $("#div_ubigeo").show();
                }
                else {
                    $("#div_ubigeo").hide();
                }
            }
        });
    }
    else
    {
        $("#div_ubigeo").hide();
    }

    
}

function ValidaDatosRegistroAccidente() {

    
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    //INFORME
    if ($.trim($("#FEC_INFORME").val())== "") {
        flg = false;
        $('[aria-owns="FEC_INFORME_dateview"]').parents("span").addClass("valError");
        objData.push({ "FEC_INFORME": [{ ErrorMessage: "Debe Seleccionar una la Fecha del Informe Preliminar" }] })
    }

    if ($.trim($("#DESC_INFORME").val()) == "") {
        flg = false;
        objData.push({ "DESC_INFORME": [{ ErrorMessage: "Debe Ingreesar Una Descripcion del Informe Preliminar" }] })
    }

    //ACCIDENTE

    if ($("#XID_TIPO_ACCIDENTE").data("kendoComboBox").value() == null || $("#XID_TIPO_ACCIDENTE").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="XID_TIPO_ACCIDENTE_listbox"]').parents("span").addClass("valError");
        objData.push({ "XID_TIPO_ACCIDENTE": [{ ErrorMessage: "Debe seleccionar un Tipo de Accidente" }] })
    }

    if ($.trim($("#FEC_ACCIDENTE").val()) == "") {
        flg = false;
        $('[aria-owns="FEC_ACCIDENTE_dateview"]').parents("span").addClass("valError");
        objData.push({ "FEC_ACCIDENTE": [{ ErrorMessage: "Debe Seleccionar la Fecha del Accidente" }] })
    }
    if ($.trim($("#HORA_ACCIDENTE").val())== "") {
        flg = false;
        objData.push({ "HORA_ACCIDENTE": [{ ErrorMessage: "Debe Ingresar la Hora del Accidente" }] })
    }
    if ($("#XPAIS").data("kendoComboBox").value() == null || $("#XPAIS").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="XPAIS_listbox"]').parents("span").addClass("valError");
        objData.push({ "XPAIS": [{ ErrorMessage: "Debe seleccionar el País" }] })
    }
    if ($.trim($("#NOM_PILOTO").val()) == "") {
        flg = false;
        objData.push({ "NOM_PILOTO": [{ ErrorMessage: "Debe Ingreesar el Nombre del Piloto" }] })
    }

    if (flg) {
        $("#divErrorRegistraAccidente").hide();
    }
    else {
        $("#divErrorRegistraAccidente").html('<strong>No se puede grabar</strong><ul id="ulListaRegistraAccidente"></ul>');
        errorAddJS("divErrorRegistraAccidente", "ulListaRegistraAccidente", objData)
    }

    return flg;
}

function ValidaCampos() {
    var muertos_trip = $("#MUERTOS_TRIP").val();
    if (muertos_trip.length == 0) { $("#MUERTOS_TRIP").val('0'); }

    var muertos_tot = $("#MUERTOS_TOT").val();
    if (muertos_tot.length == 0) { $("#MUERTOS_TOT").val('0'); }

    var graves_trip = $("#GRAVES_TRIP").val();
    if (graves_trip.length == 0) { $("#GRAVES_TRIP").val('0'); }

    var graves_tot = $("#GRAVES_TOT").val();
    if (graves_tot.length == 0) { $("#GRAVES_TOT").val('0'); }

    var leves_trip = $("#LEVES_TRIP").val();
    if (leves_trip.length == 0) { $("#LEVES_TRIP").val('0'); }

    var leves_tot = $("#LEVES_TOT").val();
    if (leves_tot.length == 0) { $("#LEVES_TOT").val('0'); }

    var cant_trip = $("#CANT_TRIP").val();
    if (cant_trip.length == 0) { $("#CANT_TRIP").val('0'); }

    var cant_pasj = $("#CANT_PASJ").val();
    if (cant_pasj.length == 0) { $("#CANT_PASJ").val('0'); }
}

function SuprimeCerosRight() {
    var muertos_trip = parseInt($("#MUERTOS_TRIP").val());
    $("#MUERTOS_TRIP").val(muertos_trip)

    var muertos_tot = parseInt($("#MUERTOS_TOT").val());
    $("#MUERTOS_TOT").val(muertos_tot)

    var graves_trip = parseInt($("#GRAVES_TRIP").val());
    $("#GRAVES_TRIP").val(graves_trip)

    var graves_tot = parseInt($("#GRAVES_TOT").val());
    $("#GRAVES_TOT").val(graves_tot)

    var leves_trip = parseInt($("#LEVES_TRIP").val());
    $("#LEVES_TRIP").val(leves_trip)

    var leves_tot = parseInt($("#LEVES_TOT").val());
    $("#LEVES_TOT").val(leves_tot)

    var cant_trip = parseInt($("#CANT_TRIP").val());
    $("#CANT_TRIP").val(cant_trip)

    var cant_pasj = parseInt($("#CANT_PASJ").val());
    $("#CANT_PASJ").val(cant_pasj)
}

function RealizaCalculo() {

    //CALCULO HORIZONTAL
    var muertos_trip = parseInt($("#MUERTOS_TRIP").val());
    var muertos_tot = parseInt($("#MUERTOS_TOT").val());
    var LblMPasj = muertos_tot - muertos_trip;
    $("#LblMPasj").html(LblMPasj);

    var graves_trip = parseInt($("#GRAVES_TRIP").val());
    var graves_tot = parseInt($("#GRAVES_TOT").val());
    var LblHGPasj = graves_tot - graves_trip;
    $("#LblHGPasj").html(LblHGPasj);

    var leves_trip = parseInt($("#LEVES_TRIP").val());
    var leves_tot = parseInt($("#LEVES_TOT").val());
    var LblHLPasj = leves_tot - leves_trip;
    $("#LblHLPasj").html(LblHLPasj);


    //CALCULO VERTICAL

    var c_cant_trip = muertos_trip + graves_trip + leves_trip;
    var c_cant_psj = LblMPasj + LblHGPasj + LblHLPasj;

    var c_cant_tot = muertos_tot + graves_tot + leves_tot;

    $("#CANT_TRIP").val(c_cant_trip);
    $("#CANT_PASJ").val(c_cant_psj);
    $("#LblTOT").html(c_cant_tot);


}

function RealizaCalculo2() {
    //RESUMEN

    var cant_trip = parseInt($("#CANT_TRIP").val());
    var cant_pasj = parseInt($("#CANT_PASJ").val());
    var LblTOT = cant_trip + cant_pasj;
    $("#LblTOT").html(LblTOT);
}

function EvaluaDatos()
{
    var cant_trip = parseInt($("#CANT_TRIP").val());
    var cant_pasj = parseInt($("#CANT_PASJ").val());
    var xcant_trip = parseInt($("#XCANT_TRIP").val());
    var xcant_pasj = parseInt($("#XCANT_PASJ").val());


    if(cant_trip!=xcant_trip)
    {
        var new_cant_trip = $("#XCANT_TRIP").val();
        $("#CANT_TRIP").val(new_cant_trip);
    }
    if (cant_pasj != xcant_pasj) {
        var new_cant_psj = $("#XCANT_PASJ").val();
        $("#CANT_PASJ").val(new_cant_psj);
    }

    var new_trip=parseInt($("#CANT_TRIP").val());
    var new_psj = parseInt($("#CANT_PASJ").val());
    var LblTOT=new_trip+new_psj;
    $("#LblTOT").html(LblTOT);

}