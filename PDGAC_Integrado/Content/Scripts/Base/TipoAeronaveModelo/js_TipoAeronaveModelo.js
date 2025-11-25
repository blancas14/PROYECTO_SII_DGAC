$(document).ready(function () {

    $("#XIDTIPOAERONAVEMODELO").kendoMultiSelect({
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains"
    });

    $("#btnRegistrarTipoAeronaveModelo").bind("click", function () {

        if (validDatosTipoAeroModeloPa()) {

            var T_MAE_TIPO_AERONAVE_MODELO = {
                ID_TIPO_AERONAVE_MODELO: 0,
                DESCRIPCION: $("#DES_MODELO_AERONAVE").val().trim(),
                ABREVIACION: $("#DES_ABREVIACION").val().trim(),
                FLG_ESTADO: $('#FLG_ESTADO').is(':checked') == true ? true : false,
                ID_USUARIO_REG: null,
                FEC_REG: null,
                ID_USUARIO_ACT: null,
                FEC_ACT: null,    
                XID_TIPO_AERONAVE_MODELO: $("#XID_TIPO_AERONAVE_MODELO").val().trim()
            }

            /*var lModeloTipoAeronave = $("#XIDTIPOAERONAVEMODELO").data('kendoMultiSelect');
            var objDataModeloTipoAeronaveAjax = [];
            $.each(lModeloTipoAeronave.value(), function (index, value) {
                var oModeloTipoAeronave = {
                    XID_MODELO_AERON_PA_LIC: value
                }
                objDataModeloTipoAeronaveAjax.push(oModeloTipoAeronave);
            });*/
            
            console.log(T_MAE_TIPO_AERONAVE_MODELO);
            //console.log(objDataModeloTipoAeronaveAjax);
        
            $.ajax({
                datatype: 'json',
                contentType: "application/json",
                url: '/TipoAeronaveModelo/SaveTipoAeronaveModelo',
                type: 'POST',
                data: JSON.stringify({ objTipoAeronaveModelo: T_MAE_TIPO_AERONAVE_MODELO/*, objDataModeloTipoAeronave: objDataModeloTipoAeronaveAjax*/ }),
                beforeSend: function () {
                    bloquoteObject();
                },
                success: function (data) {

                    console.log(data);
                    if (!data.rpta) {
                        errorAddModelo("divErrorTipoAeronaveModelo", "ulListaErrorTipoAeronaveModelo", data.errores);
                    } else {

                        $("#contenedor").modal('hide');
                        //cargarTipoResultadoExamen();
                        $('#gridTipoModeloAeronavePA').data('kendoGrid').dataSource.read();
                        $('#gridTipoModeloAeronavePA').data('kendoGrid').refresh();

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

function validDatosTipoAeroModeloPa() {
    console.log('1');
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if ($("#DES_MODELO_AERONAVE").val().trim() == "") {
        flg = false;
        objData.push({ "DES_MODELO_AERONAVE": [{ ErrorMessage: "Debe ingresar la aeronave" }] })
    }
    if ($("#DES_ABREVIACION").val().trim() == "") {
        flg = false;
        objData.push({ "DES_ABREVIACION": [{ ErrorMessage: "Debe ingresar la abreviación" }] })
    }/*
    if ($("#XIDTIPOAERONAVEMODELO").data("kendoMultiSelect").value() == null || $("#XIDTIPOAERONAVEMODELO").data("kendoMultiSelect").value() == "") {
        flg = false;
        $('[aria-owns="XIDTIPOAERONAVEMODELO_taglist XIDTIPOAERONAVEMODELO_listbox"]').parent("div").addClass("valError");
        objData.push({ "XIDTIPOAERONAVEMODELO": [{ ErrorMessage: "Debe seleccionar el modelo tipo aeronave" }] })
    }*/
    if (flg) {
        $("#divErrorTipoAeronaveModelo").hide();
    }
    else {
        $("#divErrorTipoAeronaveModelo").html('<strong>No se puede grabar</strong><ul id="ulListaErrorTipoAeronaveModelo"></ul>');
        errorAddJS("divErrorTipoAeronaveModelo", "ulListaErrorTipoAeronaveModelo", objData)
    }

    return flg;
}