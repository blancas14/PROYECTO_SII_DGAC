$(document).ready(function () {
    $("#rbtnOpcion1").attr('checked', 'checked');

    habilitaOpcion1();

    $('#rbtnOpcion1').click(function () {
        if ($('#rbtnOpcion1').is(':checked')) {
            LimpiaDatos();
            habilitaOpcion1();
        }
    });

    $('#rbtnOpcion2').click(function () {
        if ($('#rbtnOpcion2').is(':checked')) {
            LimpiaDatos();
            habilitaOpcion2();
        }
    });


    $("#btnProcesarMigracion").click(function () {
        if (ValidaDatosMigracion()) {
            var ruc = $("#RUC").val();
            var matricula = "";
            var flg_opcion = "";

            if ($('#rbtnOpcion1').is(':checked')) {
                matricula = $("#MATRICULA1").val();
                flg_opcion = "1";
            }
            if ($('#rbtnOpcion2').is(':checked')) {
                matricula = $("#MATRICULA2").val();
                flg_opcion = "2";
            }

            $.ajax({
                datatype: 'json',
                contentType: "application/json",
                url: '/MigracionAeronave/Procesa',
                type: 'POST',
                data: JSON.stringify({ matricula: matricula, ruc: ruc, flg_opcion: flg_opcion }),
                beforeSend: function () {
                    bloquoteObject();
                },
                success: function (data) {

                    console.log(data);
                    if (!data.rpta) {
                        errorAddModelo("divErrorMigracion", "ulListaErrorMigracion", data.errores);
                    } else {
                        bootbox.alert(data.errores);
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


function habilitaOpcion1() {
    $(".valError").removeClass("valError");
    $("#divErrorMigracion").hide();
    $("#MATRICULA1").removeAttr("disabled");
    $("#RUC").attr("disabled", "disabled");
    $("#MATRICULA2").attr("disabled", "disabled");
    $("#MATRICULA1").focus();
}

function habilitaOpcion2() {
    $(".valError").removeClass("valError");
    $("#divErrorMigracion").hide();
    $("#MATRICULA1").attr("disabled", "disabled");
    $("#RUC").removeAttr("disabled");
    $("#MATRICULA2").removeAttr("disabled");
    $("#MATRICULA2").focus();
}

function LimpiaDatos() {
    $("#MATRICULA1").val('');
    $("#RUC").val('');
    $("#MATRICULA2").val('');
}


function ValidaDatosMigracion() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;


    if ($('#rbtnOpcion1').is(':checked')) {
        if ($("#MATRICULA1").val().trim() == "") {
            flg = false;
            objData.push({ "MATRICULA1": [{ ErrorMessage: "Debe ingresar la Matricula" }] })
        }
    }
    if ($('#rbtnOpcion2').is(':checked')) {
        if ($("#RUC").val().trim() == "") {
            flg = false;
            objData.push({ "RUC": [{ ErrorMessage: "Debe ingresar el Ruc" }] })
        }
        if ($("#MATRICULA2").val().trim() == "") {
            flg = false;
            objData.push({ "MATRICULA2": [{ ErrorMessage: "Debe ingresar la Matricula" }] })
        }
    }

    if (flg) {
        $("#divErrorMigracion").hide();
    }
    else {
        $("#divErrorMigracion").html('<strong>No se puede grabar</strong><ul id="ulListaErrorMigracion"></ul>');
        errorAddJS("divErrorMigracion", "ulListaErrorMigracion", objData)
    }

    return flg;
}