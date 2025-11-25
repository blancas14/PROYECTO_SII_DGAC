$(document).ready(function () {

    cargaTipoModelo();
    cargaFabricante();


    $("#btnAceptarModeloPA").click(function () {

        if (validDatosModelo()) {
            var oMODELOPA = {
                ID_MODELO_PA: $("#ID_MODELO_PA").val(),
                XMODELOPA: $("#XMODELOPA").val(),
                XIDTIPOMODELOPA: $("#XIDTIPOMODELOPA").val(),
                XFABRICANTEPA: $("#XFABRICANTEPA").val(),
                DESCRIPCION: $("#DESCRIPCION").val(),
                FLG_ESTADO: $('#FLG_ESTADO').is(':checked') == true ? true : false,
                ID_USUARIO_REG: $("#ID_USUARIO_REG").val(),
                FEC_REG: $("#FEC_REG").val(),
                ID_USUARIO_ACT: $("#ID_USUARIO_ACT").val(),
                FEC_ACT: $("#FEC_ACT").val()
            };
            //console.log(oMODELOPA);

            $.ajax({
                datatype: 'json',
                contentType: "application/json",
                url: '/ModeloPA/SaveModeloPA',
                type: 'POST',
                data: JSON.stringify({ oMODELOPA: oMODELOPA }),
                beforeSend: function () {

                },
                success: function (data) {
                    console.log(data);
                    if (!data.rpta) {
                        errorAddModelo("divErrorModeloPA", "ulListaErrorModeloPA", data.errores);
                    } else {
                        $(".contenedor").modal('hide');
                        cargarGridModeloPA($("#filtro_Descripcion").val());
                    }
                }
            }).fail(function (jqxhr, textStatus, error) {
                var err = textStatus + ', ' + error;
                console.log("Request Failed: " + err);
            });

        }

    });


});


function validDatosModelo() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if ($("#DESCRIPCION").val().trim() == "") {
        flg = false;
        objData.push({ "DESCRIPCION": [{ ErrorMessage: "Debe ingresar la descripción" }] })
    }
    if ($("#XIDTIPOMODELOPA").data("kendoComboBox").value() == null || $("#XIDTIPOMODELOPA").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="XIDTIPOMODELOPA_listbox"]').parents("span").addClass("valError");
        objData.push({ "XIDTIPOMODELOPA": [{ ErrorMessage: "Debe seleccionar el tipo de modelo" }] })
    }
    if ($("#XFABRICANTEPA").data("kendoComboBox").value() == null || $("#XFABRICANTEPA").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="XFABRICANTEPA_listbox"]').parents("span").addClass("valError");
        objData.push({ "XFABRICANTEPA": [{ ErrorMessage: "Debe seleccionar el fabricante" }] })
    }
    if (flg) {
        $("#divErrorModeloPA").hide();
    }
    else {
        $("#divErrorModeloPA").html('<strong>No se puede grabar</strong><ul id="ulListaErrorModeloPA"></ul>');
        errorAddJS("divErrorModeloPA", "ulListaErrorModeloPA", objData)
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
