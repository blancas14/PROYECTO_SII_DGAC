$(document).ready(function () {
    //if ($("#DESCRIPCION").val().length == 0) {
    //    $("#DESCRIPCION").focus();
    //}
});

function validDatosTipoOcurrencia() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if ($("#DESCRIPCION").val().trim() == "") {
        flg = false;
        objData.push({ "DESCRIPCION": [{ ErrorMessage: "Debe ingresar la descripción" }] })
    }
    if (flg) {
        $("#divErrorTipoOcurrencia").hide();
    }
    else {
        $("#divErrorTipoOcurrencia").html('<strong>No se puede grabar</strong><ul id="ulListaErrorTipoOcurrencia"></ul>');
        errorAddJS("divErrorTipoOcurrencia", "ulListaErrorTipoOcurrencia", objData)
    }

    return flg;
}


$("#btnRegistrarTipoOcurrencia").bind("click", function () {


    if (validDatosTipoOcurrencia()) {


        var T_MAE_TIPO_OCURRENCIA_RAI = {
            ID_TIPO_OCURRENCIA_RAI: 0,
            DESCRIPCION: $("#DESCRIPCION").val().trim(),
            FLG_ESTADO: $('#FLG_ESTADO').is(':checked') == true ? true : false,
            ID_USUARIO_REG: null,
            FEC_REG: null,
            ID_USUARIO_ACT: null,
            FEC_ACT: null,
            XID_TIPO_OCURRENCIA_RAI: $("#XID_TIPO_OCURRENCIA_RAI").val().trim()

        }

        $.ajax({
            datatype: 'json',
            contentType: "application/json",
            url: '/TipoOcurrencia/SaveAddTipoOcurrencia',
            type: 'POST',
            data: JSON.stringify({ oTipoOcurrencia: T_MAE_TIPO_OCURRENCIA_RAI }),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {

                if (!data.rpta) {
                    errorAddModelo("divErrorTipoOcurrencia", "ulListaErrorTipoOcurrencia", data.errores);
                } else {

                    $("#contenedor").modal('hide');
                    cargarFullTipoOcurrencia();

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

function cargarFullTipoOcurrencia() {
    $.ajax({
        url: '/TipoOcurrencia/GetTiposOcurrencia', 
        type: 'GET',
        success: function (data) {
            console.log(data);
            actualizarListBox(data.l_MAE_TIPO_OCURRENCIA_RAI);  
        },
        error: function (jqxhr, textStatus, error) {
            var err = textStatus + ', ' + error;
            console.log("Request Failed: " + err);
        }
    });
}

function actualizarListBox(data) {
    console.log(data);
    var lObjetoOcurrencia = [];
    var multiselectOcurrencia = $("#l_ID_TIPO_OCURRENCIA_RAI").data("kendoMultiSelect");
    multiselectOcurrencia.setDataSource(lObjetoOcurrencia);
    multiselectOcurrencia.value([]);

    $.each(data, function (index, value) {
        var Objeto = {
            value: value.ID_TIPO_OCURRENCIA_RAI,
            text: value.DESCRIPCION
        }
        lObjetoOcurrencia.push(Objeto);
    });
    console.log(lObjetoOcurrencia);
    var multiselect = $("#l_ID_TIPO_OCURRENCIA_RAI").data("kendoMultiSelect");
    multiselect.setDataSource(lObjetoOcurrencia);
    multiselect.value([]);

}