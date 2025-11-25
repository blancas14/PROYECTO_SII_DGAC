$(document).ready(function () {
    var chkTitulo = $("#FLG_TITULO").is(':checked');
    var chkOrientacion = $("#FLG_ORIENTACION").is(':checked');
    var chkDetalle = $("#FLG_AYUDA").is(':checked');
    if (chkTitulo)
    {
        $("#divTitulo").show();
        $("#divOrientacion").hide();
        $("#divDetalle").hide();
    }
    else if (chkOrientacion) {
        $("#divTitulo").hide();
        $("#divOrientacion").show();
        $("#divDetalle").hide();
    }
    else if (chkDetalle) {
        $("#divTitulo").hide();
        $("#divOrientacion").hide();
        $("#divDetalle").show();
    }
    else
    {
        $("#divDetalle").show();
        $("#divTitulo").show();
        $("#divOrientacion").show();
    }
    $('#REFERENCIA').summernote({
        toolbar: [                    
          ['fontsize', ['fontsize']],
          ['fontname', ['fontname']],
          ['paragraph', ['paragraph']],
          ['strikethrough', ['strikethrough']],          
          ['color', ['color']],
          ['italic', ['italic']],
          ['underline', ['underline']],
          ['bold', ['bold']],
          ['ul', ['ul']],
          ['ol', ['ol']],
          ['clear', ['clear']],
          ['view', ['codeview']]/*,
          ['insert', ['link']],*/
          
        ],
        height:100
    });
        
    $('#DESCRIPCION').summernote({
        toolbar: [
          ['fontsize', ['fontsize']],
          ['fontname', ['fontname']],
          ['paragraph', ['paragraph']],
          ['strikethrough', ['strikethrough']],
          ['color', ['color']],
          ['italic', ['italic']],
          ['underline', ['underline']],
          ['bold', ['bold']],
          ['ul', ['ul']],
          ['ol', ['ol']],
          ['clear', ['clear']],
          ['view', ['codeview']]

        ],
        height: 200
    });

    $("#ID_CONTENEDORES_DSA").kendoMultiSelect({
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function (e) {
            if ($("#ID_CONTENEDORES_DSA").data("kendoMultiSelect").value().indexOf(0) >= 0) {
                this.value([0]);

            }

        }
    });

    $("#XID_RAP_LISTA_DSA").kendoComboBox({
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
        },
    });

    $("#FLG_TITULO").click(function () {
        valCheckTitulo($("#FLG_TITULO").is(':checked'));
    });

    $("#FLG_ORIENTACION").click(function () {
        valCheckOrientacion($("#FLG_ORIENTACION").is(':checked'));
    });

    $("#FLG_AYUDA").click(function () {
        valCheckDetalle($("#FLG_AYUDA").is(':checked'));
    });

    $("#PESO").autoNumeric('init', { vMin: '0.00', vMax: '9999999999999999999999999.99', aSep: '', aDec: ',' });


    //$(".note-editable").on("keypress", function () {
    //    var limiteCaracteres = 255;
    //    var caracteres = $(this).text();
    //    var totalCaracteres = caracteres.length;
    //    console.log(limiteCaracteres);
    //    //Update value
    //    $("#total-caracteres").text(totalCaracteres);

    //    //Check and Limit Charaters
    //    if (totalCaracteres >= limiteCaracteres) {
    //        return false;
    //    }
    //});

});

function valCheckTitulo(flag) {
    if (flag) {
        $("#divDetalle").hide();
        $("#divOrientacion").hide();
    }
    else {
        $("#divDetalle").show();
        $("#divOrientacion").show();
    }

}

function valCheckOrientacion(flag) {
    if (flag) {
        $("#divDetalle").hide();
        $("#divTitulo").hide();
    }
    else {
        $("#divDetalle").show();
        $("#divTitulo").show();
    }

}

function valCheckDetalle(flag) {
    if (flag) {
        $("#divOrientacion").hide();
        $("#divTitulo").hide();
    }
    else {
        $("#divOrientacion").show();
        $("#divTitulo").show();
    }

}

function validDatos() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    var chklista = $("#FLG_TITULO").is(':checked');
    var chkOrientacion = $("#FLG_ORIENTACION").is(':checked');
    var chkDetalle = $("#FLG_AYUDA").is(':checked');
    

    if (chklista)
    {
        if ($("#REFERENCIA").val().trim() == "") {
            flg = false;
            objData.push({ "REFERENCIA": [{ ErrorMessage: "Debe ingresar la referencia" }] })
        }
    } else if (chkOrientacion) {
        if ($("#REFERENCIA").val().trim() == "") {
            flg = false;
            objData.push({ "REFERENCIA": [{ ErrorMessage: "Debe ingresar la referencia" }] })
        }
    }
    else {
        if ($("#XID_RAP_LISTA_DSA").data("kendoComboBox").value() == null || $("#XID_RAP_LISTA_DSA").data("kendoComboBox").value() == "") {
                flg = false;
                $('[aria-owns="XID_RAP_LISTA_DSA_listbox"]').parents("span").addClass("valError");
                objData.push({ "XID_RAP_LISTA_DSA": [{ ErrorMessage: "Debe seleccionar el sustento" }] })
        }
        if ($("#DESCRIPCION").val().trim() == "") {
            flg = false;
            objData.push({ "DESCRIPCION": [{ ErrorMessage: "Debe ingresar la descripción" }] })
        }
    }
    
    /*
    if ($("#DESCRIPCION").val().trim() == "") {
        flg = false;
        objData.push({ "DESCRIPCION": [{ ErrorMessage: "Debe ingresar la descripción" }] })
    }
    */
    if (flg) {
        $("#divErrorMenu").hide();
    }
    else {
        $("#divErrorMenu").html('<strong>No se puede grabar</strong><ul id="ulListaErrorMenu"></ul>');
        errorAddJS("divErrorMenu", "ulListaErrorMenu", objData)
    }

    return flg;
}

$("#btnRegistrarContenido").click(function () {
    if (validDatos()) {

        var T_GENM_CONTENIDO_LISTA_DSA = {
            XID_CONTENIDO_LISTA_DSA: $("#XID_CONTENIDO_LISTA_DSA").val(),
            XID_LISTA_VERIFICACION_DSA: $("#XID_LISTA_VERIFICACION_DSA").val(),
            REFERENCIA: $("#REFERENCIA").val(),
            DESCRIPCION: $("#DESCRIPCION").val(),
            ORDEN: $("#ORDEN").val(),
            ID_CONTENIDO_ORIGEN: 0,
            FLG_TITULO: $('#FLG_TITULO').is(':checked') == true ? true : false,
            FLG_AYUDA: $('#FLG_AYUDA').is(':checked') == true ? true : false,
            FLG_ESTADO: $('#FLG_ESTADO').is(':checked') == true ? true : false,
            FLG_ORIENTACION: $('#FLG_ORIENTACION').is(':checked') == true ? true : false,
            ID_USUARIO_REG: $("#ID_USUARIO_REG").val(),
            FEC_REG: $("#FEC_REG").val(),
            ID_USUARIO_ACT: $("#ID_USUARIO_ACT").val(),
            FEC_ACT: $("#FEC_ACT").val(),
            XID_RAP_LISTA_DSA: $("#XID_RAP_LISTA_DSA").val(),
            PESO: $("#PESO").val(),
            INDICE: $("#INDICE").val(),
            //ID_CONTENEDORES_DSA: $("#ID_CONTENEDORES_DSA").data("kendoMultiSelect").value(),
        };

        $.ajax({
            datatype: 'json',
            contentType: "application/json",
            url: '/ContenidoListaDSA/SaveContenido',
            type: 'POST',
            data: JSON.stringify({ objContenidoLista: T_GENM_CONTENIDO_LISTA_DSA }),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {
                console.log(data);
                if (!data.rpta) {
                    errorAddModelo("divErrorMenu", "ulListaErrorMenu", data.errores);
                } else {
                    $("#contenedor").modal('hide');
                    window.location = '/ContenidoListaDSA/Index?Index=' + data.listaverificacion;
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