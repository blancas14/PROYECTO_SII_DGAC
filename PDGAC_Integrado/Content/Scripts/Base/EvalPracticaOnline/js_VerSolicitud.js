var maxLength = 3800;
$(document).ready(function () {
    //$(window).load(function () {

        $("#btnAprobarSolicitud").on("click", function (e) {
            e.preventDefault();

            var idx = $("#XID_EVAL_PRACTICA_ONLINE").val();
            var txt_observacion = $("#OBSERVACION").val().trim();
            //console.log(idx);

            bootbox.confirm("¿Estas seguro de Aprobar la Solicitud del Personal Aeronáutico?", function (result) {
                if (result) {

                    var url = '/EvalPracticaOnline/SaveEstadoSolicitud';

                
                    console.log(url);
                    $.ajax({
                        datatype: 'json',
                        contentType: "application/json",
                        url: url,
                        type: 'POST',
                        data: JSON.stringify({ objIndex: idx, objFlag: 1, objObservacion: txt_observacion }),
                        beforeSend: function () {
                            bloquoteObject();
                            $("#btnAprobarSolicitud").toggleDisable();
                        },
                        success: function (data) {
                            console.log(data);
                            if (!data.rpta) {
                                errorAddModelo("divError", "ulListaError", data.errores);
                            } else {
                                window.location = "/EvalPracticaOnline/Index";
                            }
                            $("#btnAprobarSolicitud").toggleEnable();
                            desbloqObject();
                        }
                    });


                }
            });


        });

        $("#btnDesaprobarSolicitud").on("click", function (e) {
            e.preventDefault();

            var idx = $("#XID_EVAL_PRACTICA_ONLINE").val();
            var txt_observacion = $("#OBSERVACION").val().trim();
            //console.log(idx);
            if (txt_observacion == "") return bootbox.alert("Ingrese una Observación");

            
            bootbox.confirm("¿Estas seguro de Desaprobar la Solicitud del Personal Aeronáutico?", function (result) {
                if (result) {

                    var url = '/EvalPracticaOnline/SaveEstadoSolicitud';


                    console.log(url);
                    $.ajax({
                        datatype: 'json',
                        contentType: "application/json",
                        url: url,
                        type: 'POST',
                        data: JSON.stringify({ objIndex: idx, objFlag: 0, objObservacion: txt_observacion }),
                        beforeSend: function () {
                            bloquoteObject();
                            $("#btnAprobarSolicitud").toggleDisable();
                        },
                        success: function (data) {
                            console.log(data);
                            if (!data.rpta) {
                                errorAddModelo("divError", "ulListaError", data.errores);
                            } else {
                                window.location = "/EvalPracticaOnline/Index";
                            }
                            $("#btnAprobarSolicitud").toggleEnable();
                            desbloqObject();
                        }
                    });


                }
            });


        });

        $('#OBSERVACION').keyup(function () {
            var length = $(this).val().length;
            var length = maxLength - length;
            $('#charsObservacion').text(length + ' caracteres restantes');
        });

   // });

    

});
