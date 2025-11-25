$(document).ready(function () {
    
    var tipo = $("#ID_TIPO_CONTENIDO_PS").val();
    
    if (tipo != 1) {
        $("#divDetalle").hide();
    }
    else {
        $("#divDetalle").show();
    }
    
    $("#ID_TIPO_CONTENIDO_PS").kendoComboBox({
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
            else {
                if ($("#ID_TIPO_CONTENIDO_PS").data("kendoComboBox").value() != 1)
                {
                    $("#divDetalle").hide();
                } else {
                    $("#divDetalle").show();
                }
            }
        },
    });

    $("#ID_FACTOR_PS").kendoComboBox({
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
        height: 100
    });

    //$('#DESCRIPCION').summernote({
    //    toolbar: [
    //      ['fontsize', ['fontsize']],
    //      ['fontname', ['fontname']],
    //      ['paragraph', ['paragraph']],
    //      ['strikethrough', ['strikethrough']],
    //      ['color', ['color']],
    //      ['italic', ['italic']],
    //      ['underline', ['underline']],
    //      ['bold', ['bold']],
    //      ['ul', ['ul']],
    //      ['ol', ['ol']],
    //      ['clear', ['clear']],
    //      ['view', ['codeview']]

    //    ],
    //    height: 200
    //});


});


function validDatos() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    var tipo = $("#ID_TIPO_CONTENIDO_PS").val();

    if (tipo == 1) {
        
        if ($("#ID_TIPO_CONTENIDO_PS").data("kendoComboBox").value() == null || $("#ID_TIPO_CONTENIDO_PS").data("kendoComboBox").value() == "") {
            flg = false;
            $('[aria-owns="ID_TIPO_CONTENIDO_PS_listbox"]').parents("span").addClass("valError");
            objData.push({ "ID_TIPO_CONTENIDO_PS": [{ ErrorMessage: "Debe seleccionar el tipo de contenido" }] })
        }
        if ($("#REFERENCIA").val().trim() == "") {
            flg = false;
            objData.push({ "REFERENCIA": [{ ErrorMessage: "Debe ingresar la pregunta" }] })
        }
        if ($("#ID_FACTOR_PS").data("kendoComboBox").value() == null || $("#ID_FACTOR_PS").data("kendoComboBox").value() == "") {
            flg = false;
            $('[aria-owns="ID_FACTOR_PS_listbox"]').parents("span").addClass("valError");
            objData.push({ "ID_FACTOR_PS": [{ ErrorMessage: "Debe seleccionar el factor" }] })
        }
        
    } else {
        if ($("#ID_TIPO_CONTENIDO_PS").data("kendoComboBox").value() == null || $("#ID_TIPO_CONTENIDO_PS").data("kendoComboBox").value() == "") {
            flg = false;
            $('[aria-owns="ID_TIPO_CONTENIDO_PS_listbox"]').parents("span").addClass("valError");
            objData.push({ "ID_TIPO_CONTENIDO_PS": [{ ErrorMessage: "Debe seleccionar el sustento" }] })
        }
        if ($("#REFERENCIA").val().trim() == "") {
            flg = false;
            objData.push({ "REFERENCIA": [{ ErrorMessage: "Debe ingresar la pregunta" }] })
        }

    }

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

        var T_GENM_CONTENIDO_LISTA_PS = {
            XID_CONTENIDO_LISTA_PS: $("#XID_CONTENIDO_LISTA_PS").val(),
            XID_LISTA_PRUEBA_SEGURIDAD: $("#XID_LISTA_PRUEBA_SEGURIDAD").val(),
            REFERENCIA: $("#REFERENCIA").val(),
            DESCRIPCION: $("#DESCRIPCION").val(),
            ORDEN: $("#ORDEN").val(),
            ID_CONTENIDO_ORIGEN: 0,
            FLG_ESTADO: $('#FLG_ESTADO').is(':checked') == true ? true : false,            
            ID_TIPO_CONTENIDO_PS: $("#ID_TIPO_CONTENIDO_PS").val(),
            ID_FACTOR_PS: $("#ID_FACTOR_PS").val()
            
        };

        $.ajax({
            datatype: 'json',
            contentType: "application/json",
            url: '/ContenidoListaPS/SaveContenido',
            type: 'POST',
            data: JSON.stringify({ objContenidoListaPS: T_GENM_CONTENIDO_LISTA_PS }),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {
                console.log(data);
                if (!data.rpta) {
                    errorAddModelo("divErrorMenu", "ulListaErrorMenu", data.errores);
                } else {
                    $("#contenedor").modal('hide');
                    window.location = '/ContenidoListaPS/Index?Index=' + data.listaps;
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