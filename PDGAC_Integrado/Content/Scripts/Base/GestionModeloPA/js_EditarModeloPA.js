$(document).ready(function () {

    //cargaTipoModelo();
    //cargaFabricante();

    
    $("#ID_TIPO_MODELO_PA").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            // selectedIndex of -1 indicates custom value
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            } else {
                
                if ($.trim($("#ID_TIPO_MODELO_PA").data("kendoComboBox").value()) != "" || $("#ID_TIPO_MODELO_PA").data("kendoComboBox").value() != null)
                {
                    
                    if ($.trim($("#ID_TIPO_MODELO_PA").data("kendoComboBox").value()) == 2) {
                        $("#divAeronave").show();
                        $("#divNoAeronave").hide();
                    } else {
                        $("#divNoAeronave").show();
                        $("#divAeronave").hide();
                    }
                }
                
            }
        }
    });

    $("#Id_Fabricante_PA").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            // selectedIndex of -1 indicates custom value
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
        }
    });

    $("#Id_Fabricante_PAN").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            // selectedIndex of -1 indicates custom value
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
        }
    });

    $("#XID_TIPO_AERONAVE").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            // selectedIndex of -1 indicates custom value
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
        }
    });


    $("#btnAceptarModeloPA").click(function () {

        if (validDatosModelo()) {
            var oMODELOPA = {
                ID_MODELO_PA: $("#ID_MODELO_PA").val(),
                XMODELOPA: $("#XMODELOPA").val(),
                ID_TIPO_MODELO_PA: $("#ID_TIPO_MODELO_PA").val(),
                XFABRICANTEPA: $("#Id_Fabricante_PAN").val(),
                XID_FABRICANTE_PA: $("#Id_Fabricante_PA").val(),
                DESCRIPCION: $("#DESCRIPCION_MODELO").val(),
                FLG_ESTADO: $('#FLG_ESTADO').is(':checked') == true ? true : false,
                ID_USUARIO_REG: $("#ID_USUARIO_REG").val(),
                FEC_REG: $("#FEC_REG").val(),
                ID_USUARIO_ACT: $("#ID_USUARIO_ACT").val(),
                FEC_ACT: $("#FEC_ACT").val(),
                XID_TIPO_AERONAVE: $("#XID_TIPO_AERONAVE").val()
            };
            //console.log(oMODELOPA);

            $.ajax({
                datatype: 'json',
                contentType: "application/json",
                url: '/GestionModeloPA/SaveModeloPA',
                type: 'POST',
                data: JSON.stringify({ oMODELOPA: oMODELOPA }),
                beforeSend: function () {
                    bloquoteObject();
                },
                success: function (data) {
                    console.log(data);
                    if (!data.rpta) {
                        errorAddModelo("divErrorModeloPA", "ulListaErrorModeloPA", data.errores);
                    } else {
                        $(".contenedor").modal('hide');
                        cargarGridModeloPA($("#filtro_Descripcion").val());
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

    $("#btnAddFabricante").click(function () {
        addFabricante()
    });

    $("#btnAddFabricantes").click(function () {
        addFabricante()
    });
    
    var Id_Tipo_Modelo = $.trim($("#ID_TIPO_MODELO_PA").data("kendoComboBox").value());

    if (Id_Tipo_Modelo == 2) {
        $("#divAeronave").show();
        $("#divNoAeronave").hide();
    } else {
        $("#divNoAeronave").show();
        $("#divAeronave").hide();
    }

});


function addFabricante() {
    
    var url = '/GestionModeloPA/FabricantePA';
    var divModal = $(this).attr('data-div');
    var divContenedor = $(this).attr('data-contenedor');

    var seccionModal = ".seccionModal2";
    var seccionContenedor = ".contenedor2";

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

}

function validDatosModelo() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    var Id_Modelo = $.trim($("#ID_TIPO_MODELO_PA").data("kendoComboBox").value());

    if (Id_Modelo == 2) {
        if ($("#DESCRIPCION_MODELO").val().trim() == "") {
            flg = false;
            objData.push({ "DESCRIPCION_MODELO": [{ ErrorMessage: "Debe ingresar la descripción" }] })
        }
        if ($("#ID_TIPO_MODELO_PA").data("kendoComboBox").value() == null || $("#ID_TIPO_MODELO_PA").data("kendoComboBox").value() == "") {
            flg = false;
            $('[aria-owns="ID_TIPO_MODELO_PA_listbox"]').parents("span").addClass("valError");
            objData.push({ "ID_TIPO_MODELO_PA": [{ ErrorMessage: "Debe seleccionar el tipo de modelo" }] })
        }
        if ($("#Id_Fabricante_PA").data("kendoComboBox").value() == null || $("#Id_Fabricante_PA").data("kendoComboBox").value() == "") {
            flg = false;
            $('[aria-owns="Id_Fabricante_PA_listbox"]').parents("span").addClass("valError");
            objData.push({ "Id_Fabricante_PA": [{ ErrorMessage: "Debe seleccionar el fabricante" }] })
        }
        if ($("#XID_TIPO_AERONAVE").data("kendoComboBox").value() == null || $("#XID_TIPO_AERONAVE").data("kendoComboBox").value() == "") {
            flg = false;
            $('[aria-owns="XID_TIPO_AERONAVE_listbox"]').parents("span").addClass("valError");
            objData.push({ "XID_TIPO_AERONAVE": [{ ErrorMessage: "Debe seleccionar el tipo de aeronave" }] })
        }
        if (flg) {
            $("#divErrorModeloPA").hide();
        }
        else {
            $("#divErrorModeloPA").html('<strong>No se puede grabar</strong><ul id="ulListaErrorModeloPA"></ul>');
            errorAddJS("divErrorModeloPA", "ulListaErrorModeloPA", objData)
        }
    } else {
        if ($("#DESCRIPCION_MODELO").val().trim() == "") {
            flg = false;
            objData.push({ "DESCRIPCION_MODELO": [{ ErrorMessage: "Debe ingresar la descripción" }] })
        }
        if ($("#ID_TIPO_MODELO_PA").data("kendoComboBox").value() == null || $("#ID_TIPO_MODELO_PA").data("kendoComboBox").value() == "") {
            flg = false;
            $('[aria-owns="ID_TIPO_MODELO_PA_listbox"]').parents("span").addClass("valError");
            objData.push({ "ID_TIPO_MODELO_PA": [{ ErrorMessage: "Debe seleccionar el tipo de modelo" }] })
        }
        if ($("#Id_Fabricante_PAN").data("kendoComboBox").value() == null || $("#Id_Fabricante_PAN").data("kendoComboBox").value() == "") {
            flg = false;
            $('[aria-owns="Id_Fabricante_PAN_listbox"]').parents("span").addClass("valError");
            objData.push({ "Id_Fabricante_PAN": [{ ErrorMessage: "Debe seleccionar el fabricante" }] })
        }
        if (flg) {
            $("#divErrorModeloPA").hide();
        }
        else {
            $("#divErrorModeloPA").html('<strong>No se puede grabar</strong><ul id="ulListaErrorModeloPA"></ul>');
            errorAddJS("divErrorModeloPA", "ulListaErrorModeloPA", objData)
        }
    }
    

    return flg;
}


function cargaTipoModelo() {
    //alert('2')
    $.ajax({
        datatype: 'json',
        url: '/ModeloPA/cargaTipoModelo',
        type: 'POST',
        beforeSend: function () {
            // bloquoteModal('frmModCiudad');
        },
        success: function (JsonResponse) {

            // desbloqModal('frmModCiudad');

            $("#XIDTIPOMODELOPA").html('');

            $("#XIDTIPOMODELOPA").kendoComboBox({
                placeholder: "Seleccione",
                dataTextField: "DESCRIPCION",
                dataValueField: "XTIPOMODELOPA",
                filter: "contains",
                dataSource: JsonResponse.l_TipoModelo,
                change: function () {
                    var cmb = this;
                    //alert(cmb);
                    // selectedIndex of -1 indicates custom value
                    if (cmb.selectedIndex < 0) {
                        cmb.value('');
                    } /*else {
                                onChangecb();
                            }*/
                },

            });

            //  console.log(JsonResponse.l_TipoModelo);


        }
    }).fail(function (jqxhr, textStatus, error) {
        var err = textStatus + ', ' + error;
        console.log("Request Failed: " + err);
    });
}

function cargaFabricante() {

    $.ajax({
        datatype: 'json',
        url: '/ModeloPA/cargaFabricante',
        type: 'POST',
        beforeSend: function () {
            // bloquoteModal('frmModCiudad');
        },
        success: function (JsonResponse) {

            // desbloqModal('frmModCiudad');

            $("#XFABRICANTEPA").html('');

            $("#XFABRICANTEPA").kendoComboBox({
                placeholder: "Seleccione",
                dataTextField: "DESCRIPCION",
                dataValueField: "XFABRICANTEPA",
                filter: "contains",
                dataSource: JsonResponse.l_Fabricante,
                change: function () {
                    var cmb = this;
                    //alert(cmb);
                    // selectedIndex of -1 indicates custom value
                    if (cmb.selectedIndex < 0) {
                        cmb.value('');
                    } /*else {
                                onChangecb();
                            }*/
                },

            });

            // console.log(JsonResponse.l_Fabricante);


        }
    }).fail(function (jqxhr, textStatus, error) {
        var err = textStatus + ', ' + error;
        console.log("Request Failed: " + err);
    });
}
