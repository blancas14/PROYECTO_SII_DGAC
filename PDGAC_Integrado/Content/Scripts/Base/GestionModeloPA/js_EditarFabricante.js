$(document).ready(function () {


    $("#btnAceptarFabricantePA").click(function () {

        if (validDatosFabricantePA()) {

            var oFABRICANTEPA = {
                ID_FABRICANTE_PA: $("#ID_FABRICANTE_PA").val(),
                XFABRICANTEPA: $("#XFABRICANTEPA").val(),
                DESCRIPCION: $("#DESCRIPCION").val(),
                FLG_ESTADO: $('#FLG_ESTADO_FABRI').is(':checked') == true ? true : false,
                ID_USUARIO_REG: $("#ID_USUARIO_REG").val(),
                FEC_REG: $("#FEC_REG").val(),
                ID_USUARIO_ACT: $("#ID_USUARIO_ACT").val(),
                FEC_ACT: $("#FEC_ACT").val()
            };
            //console.log(oFABRICANTEPA);
            $.ajax({
                datatype: 'json',
                contentType: "application/json",
                url: '/FabricantePA/SaveFabricantePA',
                type: 'POST',
                data: JSON.stringify({ oFABRICANTEPA: oFABRICANTEPA }),
                beforeSend: function () {

                },
                success: function (data) {
                    console.log(data);
                    if (!data.rpta) {
                        errorAddModelo("divErrorFabricantePA", "ulListaErrorFabricantePA", data.errores);
                    } else {
                        $(".contenedor2").modal('hide');
                        cargaFabricante();
                    }
                }
            }).fail(function (jqxhr, textStatus, error) {
                var err = textStatus + ', ' + error;
                console.log("Request Failed: " + err);
            });
        }
    });

});

function validDatosFabricantePA() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if ($("#DESCRIPCION").val().trim() == "") {
        flg = false;
        objData.push({ "DESCRIPCION": [{ ErrorMessage: "Debe ingresar la descripción" }] })
    }
    if (flg) {
        $("#divErrorFabricantePA").hide();
    }
    else {
        $("#divErrorFabricantePA").html('<strong>No se puede grabar</strong><ul id="ulListaErrorFabricantePA"></ul>');
        errorAddJS("divErrorFabricantePA", "ulListaErrorFabricantePA", objData)
    }

    return flg;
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
            var lObjeto = [];
            var multiselectPV = $("#Id_Fabricante_PA").data("kendoComboBox");
            multiselectPV.setDataSource(lObjeto);
            multiselectPV.value([]);

            lObjeto.push({
                value: "",
                text: ""
            });
            $.each(JsonResponse.l_Fabricante, function (index, value) {
                var Objeto = {
                    value: value.XFABRICANTEPA,
                    text: value.DESCRIPCION
                }
                lObjeto.push(Objeto);
            });
            var multiselect = $("#Id_Fabricante_PA").data("kendoComboBox");
            multiselect.setDataSource(lObjeto);
            multiselect.value([]);

            var lObjetoF = [];
            var multiselectPV = $("#Id_Fabricante_PAN").data("kendoComboBox");
            multiselectPV.setDataSource(lObjetoF);
            multiselectPV.value([]);

            lObjetoF.push({
                value: "",
                text: ""
            });
            $.each(JsonResponse.l_Fabricante, function (index, value) {
                var Objeto = {
                    value: value.XFABRICANTEPA,
                    text: value.DESCRIPCION
                }
                lObjetoF.push(Objeto);
            });
            var multiselect = $("#Id_Fabricante_PAN").data("kendoComboBox");
            multiselect.setDataSource(lObjetoF);
            multiselect.value([]);
            

            

            // console.log(JsonResponse.l_Fabricante);


        }
    }).fail(function (jqxhr, textStatus, error) {
        var err = textStatus + ', ' + error;
        console.log("Request Failed: " + err);
    });
}