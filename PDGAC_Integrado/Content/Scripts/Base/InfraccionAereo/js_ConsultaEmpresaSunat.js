$(document).ready(function () {

    $("#btnBuscarPerJuridica").click(function (e) {
        var Ruc = $("#NUM_RUC").val();
        $("#divError").hide();
        $.ajax({
            datatype: 'json',
            contentType: "application/json",
            url: '/PersonaJuridica/BuscarPersonaJuridica',
            type: 'POST',
            data: JSON.stringify({ Ruc: Ruc }),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (JsonResponse) {

                if (!JsonResponse.rpta) {
                    errorAddModelo("divError", "ulListaError", JsonResponse.lista);
                } else {
                    var data = JsonResponse.l_Persona_Juridica;
                    console.log(data);
                    $("#TXT_RAZONSOCIAL").val(data[0].RAZON_SOCIAL);
                    $("#TXT_DIRECCION").val(data[0].DIRECCION);
                    $("#NUM_RUC").removeAttr("readonly").attr("readonly", "readonly");
                    $("#TXT_PAIS").val('PERU');
                    $("#TXT_DEPARTAMENTO").val(data[0].DESC_DEPARTAMENTO);
                    $("#TXT_PROVINCIA").val(data[0].DESC_PROVINCIA);
                    $("#TXT_DISTRITO").val(data[0].DESC_DISTRITO);
                    $("#TXT_CONDICION").val(data[0].DESC_CONDICION);


                }
                desbloqObject();
            }
        }).fail(function (jqxhr, textStatus, error) {
            var err = textStatus + ', ' + error;
            console.log("Request Failed: " + err);
            desbloqObject();
        });


    });

    $("#btnLimpiarConsulta").click(function (e) {
        $("#TXT_RAZONSOCIAL").val('');
        $("#TXT_DIRECCION").val('');
        $("#TXT_RAZONSOCIAL").val('');
        $("#NUM_RUC").val('');
        $("#TXT_PAIS").val('');
        $("#TXT_DEPARTAMENTO").val('');
        $("#TXT_PROVINCIA").val('');
        $("#TXT_DISTRITO").val('');
        $("#TXT_CONDICION").val('');
        $("#NUM_RUC").removeAttr("readonly");
        $("#NUM_RUC").focus();
        $("#divError").hide();

    });

    $("#btnAdicionarConsulta").click(function (e) {

        
        $('#TXT_DOCUMENTO_INFRACTOR').val($("#NUM_RUC").val());
        $('#TXT_NOMBRE_INFRACTOR').val($("#TXT_RAZONSOCIAL").val());
        $("#contenedor2").modal('hide');
    });


});