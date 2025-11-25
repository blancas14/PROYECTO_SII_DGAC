$(function () {

    $('#habilitarExamen').click(function () {
        var url = $(this).data('url');
        var baseUrl = url.split('?')[0];
        var urlParams = new URLSearchParams(url.split('?')[1]);
        console.log(baseUrl);
        var v_XID_EVALUACION_COMLING_PVE = urlParams.get('XID_EVALUACION_COMLING_PVE'); 


        bootbox.confirm({
            message: "¿Estás seguro de que deseas habilitar el examen?",
            buttons: {
                confirm: {
                    label: 'Sí',
                    className: 'btn-primary'
                },
                cancel: {
                    label: 'No',
                    className: 'btn-default'
                }
            },
            callback: function (result) {
                if (result) {
                
                    var objData = {
                        XID_EVALUACION_COMLING_PVE: v_XID_EVALUACION_COMLING_PVE
                    };
                    console.log(objData);

                    $.ajax({
                        type: "POST",
                        dataType: "json",
                        url: baseUrl,
                        data: objData,
                        beforeSend: function () {
                            bloquoteObject();
                        },
                        success: function (data) {
                            if (!data.Rpta) {
                                //showErrorModelState("frmUpdateExamenTeoricoPve", data.Errors);
                            } else {
                                //updateExamenTeoricoPve(objData.COD_EXAMEN_TEORICO, objData.ID_EVENTO_EXAMEN_PVE);
                                //buildPartialExamenTeoricoPve();
                                $("#contenedor").modal("hide");
                            }
                            desbloqObject();
                        }
                    });

                }
            }
        });
    });

    $('#cancelarExamen').click(function () {


        var url = $(this).data('url');
        var baseUrl = url.split('?')[0];
        var urlParams = new URLSearchParams(url.split('?')[1]);
        console.log(baseUrl);
        var v_XID_EVALUACION_COMLING_PVE = urlParams.get('XID_EVALUACION_COMLING_PVE');

        bootbox.confirm({
            title: "¿Está seguro de cancela el examen?",
            message: '<div class="form-group">' +
                '<label class="control-label asterisco">Motivo</label>' +
                '<textarea id="MOTIVO" name="MOTIVO" class="form-control" style="width:100%; text-transform: none;" autocomplete="off" placeholder="Ingrese un motivo." rows="5" maxlength="4000"></textarea>' +
                '</div>',
            buttons: {
                confirm: {
                    label: 'Sí',
                    className: 'btn-primary'
                },
                cancel: {
                    label: 'No',
                    className: 'btn-default'
                }
            },
            callback: function (result) {
                if (result) {

                    var MOTIVO = $('#MOTIVO').val(); 
                    if (!MOTIVO) {
                        bootbox.alert('Debe ingresar el motivo');
                        return false;
                    } else {
                        var objData = {
                            XID_EVALUACION_COMLING_PVE: v_XID_EVALUACION_COMLING_PVE,
                            MOTIVO: MOTIVO
                        };
                        console.log(objData);

                        $.ajax({
                            type: "POST",
                            dataType: "json",
                            url: baseUrl,
                            data: objData,
                            beforeSend: function () {
                                bloquoteObject();
                            },
                            success: function (data) {
                                if (!data.Rpta) {
                                    //showErrorModelState("frmUpdateExamenTeoricoPve", data.Errors);
                                } else {
                                    //updateExamenTeoricoPve(objData.COD_EXAMEN_TEORICO, objData.ID_EVENTO_EXAMEN_PVE);
                                    //buildPartialExamenTeoricoPve();
                                    $("#contenedor").modal("hide");
                                }
                                desbloqObject();
                            }
                        });
                    }

                    
                }
            }
        });
    });

    $('#terminarExamen').click(function () {
        var url = $(this).data('url');
        var baseUrl = url.split('?')[0];
        var urlParams = new URLSearchParams(url.split('?')[1]);
        console.log(baseUrl);
        var v_XID_EVALUACION_COMLING_PVE = urlParams.get('XID_EVALUACION_COMLING_PVE');


        bootbox.confirm({
            message: "¿Estás seguro de que deseas terminar el examen?",
            buttons: {
                confirm: {
                    label: 'Sí',
                    className: 'btn-primary'
                },
                cancel: {
                    label: 'No',
                    className: 'btn-default'
                }
            },
            callback: function (result) {
                if (result) {

                    var objData = {
                        XID_EVALUACION_COMLING_PVE: v_XID_EVALUACION_COMLING_PVE
                    };
                    console.log(objData);

                    $.ajax({
                        type: "POST",
                        dataType: "json",
                        url: baseUrl,
                        data: objData,
                        beforeSend: function () {
                            bloquoteObject();
                        },
                        success: function (data) {
                            if (!data.Rpta) {
                                //showErrorModelState("frmSaveEvaluacionComlingPve", data.Errors);
                            } else {
                                //buildPartialExamenTeoricoPve();
                                $("#contenedor").modal("hide");
                            }
                            desbloqObject();
                        }
                    });

                }
            }
        });
    });



});