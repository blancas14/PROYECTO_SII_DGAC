function wordCount(value) {
    return $.trim(value.replace(/<.*?>/g, " "))
      .replace(/['";:,.?\-!]+/g, '')
      .match(/\S+/g).length;
}

function CharCount(value) {
    return value.replace(/<[^>]+>/g, "").length;
}

var maxLength = $("#DETALLE_NOTIF").attr("data-maxhtmllength");

$(document).ready(function () {

    

    $("#DETALLE_NOTIF").kendoEditor({
        tools: [
            "bold",
            "italic",
            "underline",
            "strikethrough",
            "justifyLeft",
            "justifyCenter",
            "justifyRight",
            "justifyFull",
            "insertUnorderedList",
            "insertOrderedList",
            "indent",
            "outdent",
            "tableWizard",
            "createTable",
            "addRowAbove",
            "addRowBelow",
            "addColumnLeft",
            "addColumnRight",
            "deleteRow",
            "deleteColumn",
            "mergeCellsHorizontally",
            "mergeCellsVertically",
            "splitCellHorizontally",
            "splitCellVertically",
            "formatting",
            "cleanFormatting"
        ],
        //encoded: false ,
        keyup: function (e) {
            $("#words").text(wordCount(this.value()) + " words");
            $("#Caracteres").text(CharCount(this.value()) + " caracteres de " + maxLength);
        }
    });


    $("#DETALLE_NOTIF").closest("table.k-editor").addClass("small-editor");

    
    $("#XID_ESTADO_SOLICITUD").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            $("#divAdjuntoPersonal").hide();
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
                
            }
            else {
                if ($.trim($("#XID_ESTADO_SOLICITUD").data("kendoComboBox").value()) != "" && $("#XID_ESTADO_SOLICITUD").data("kendoComboBox").value() != null) {
                    $.ajax({
                        datatype: 'json',
                        url: '/BandejaOnlineRPAS/EvaluaTipoEstado',
                        type: 'POST',
                        contentType: "application/json",
                        data: JSON.stringify({
                            XID_ESTADO_SOLICITUD: $.trim($("#XID_ESTADO_SOLICITUD").data("kendoComboBox").value())
                        }),
                        beforeSend: function () {
                            bloquoteObject();
                        },
                        success: function (data) {
                            if (!data.rpta) {
                                $("#divAdjuntoPersonal").hide();
                            }
                            else {
                                $("#divAdjuntoPersonal").show();
                            }
                            desbloqObject();
                        }

                    }).fail(function (jqxhr, textStatus, error) {
                        var err = textStatus + ', ' + error;
                        desbloqObject();
                    });
                }
            }
        },
    });



    //$("#btnSendNotification").click(function () {
    $("#NOTIFICACION").submit(function (e) {

        var formData = new FormData(document.getElementById("NOTIFICACION"));

        if (!ValidCorreoPara()) return false;

        else {

            var totalFile = document.getElementById("FileAdjunto").files.length;
            for (var i = 0; i < totalFile; i++) {
                var file = document.getElementById("FileAdjunto").files[i];
                formData.append("File", file);
            }

            formData.append("XID_SOLICITUD_RPAS_INI", $("#XID_SOLICITUD_RPAS").val());

            $('#tbl_Para tr').each(function () {
                formData.append("l_Para_Correo", $(this).closest('tr').find("span.correo").html());
            });

            $('#tbl_CC tr').each(function () {
                formData.append("l_CC_Correo", $(this).closest('tr').find("span.correo").html());
            });


            e.preventDefault();

            $.ajax({
                type: 'POST',
                url: "/BandejaOnlineRPAS/SendNotification",
                data: formData,
                dataType: "json",
                contentType: false,
                processData: false,
                beforeSend: function () {
                    bloquoteObject();
                },
                success: function (data) {
                    if (!data.rpta) {
                        errorAddModelo("divErrorNotificacion", "ulListaErrorNotificacion", data.errores);
                    } else {
                        $("#contenedor").modal('hide');
                        //MOSTRAMOS UN MENSAJE AMIGABLE
                        bootbox.alert({
                            message: data.message,
                            callback: function () {
                                window.location.reload();
                            }
                        })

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

$('body').on("click", ".btnRemoveEmail", function () {
    $(this).closest('tr').remove();
});

function ValidCorreoPara() {
    debugger;

    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if ($("#XID_ESTADO_SOLICITUD").data("kendoComboBox").value() == null || $("#XID_ESTADO_SOLICITUD").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="XID_ESTADO_SOLICITUD_listbox"]').parents("span").addClass("valError");
        objData.push({ "XID_ESTADO_SOLICITUD": [{ ErrorMessage: "Debe seleccionar el estado" }] })
    }

    if ($('#tbl_Para tr').length == 0) {
        flg = false;
        objData.push({ "tbl_Para": [{ ErrorMessage: "Debe ingresar como mínimo un correo" }] })
    }

    var _char = CharCount($("#DETALLE_NOTIF").data("kendoEditor").value());

    if (_char > maxLength) {
        flg = false;
        objData.push({ "DETALLE_NOTIF": [{ ErrorMessage: "Ha superado el limite de caracteres" }] })
        $("#Caracteres").addClass("text-danger");
    }
    if (_char ==  null || _char == 0) {
        flg = false;
        objData.push({ "DETALLE_NOTIF": [{ ErrorMessage: "Debe Ingresar un mensaje" }] })
    }

    if (flg) {
        $("#divErrorNotificacion").hide();
    }
    else {
        $("#divErrorNotificacion").html('<strong>No se puede grabar</strong><ul id="ulListaErrorNotificacion"></ul>');
        errorAddJS("divErrorNotificacion", "ulListaErrorNotificacion", objData)
    }

    return flg;
}
