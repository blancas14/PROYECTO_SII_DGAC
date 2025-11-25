$(function () {

    var start = $("#FEC_EXPEDICION").css("width", "100%").kendoDatePicker({
        change: function (e) {
            var dt = e.sender;
            var value = dt.value();

            if (value === null) {
                value = kendo.parseDate(dt.element.val(),
                dt.options.parseFormats)
            }
            if (value < dt.min()) {
                dt.value(dt.min())
            } else if (value > dt.max()) {
                dt.value(dt.max())
            }

            var d = new Date(start.value());
            
            end.value("");
            end.min(d);
            end.value(new Date(d.getFullYear() + 3, d.getMonth(), d.getDate()));

        }
    }).data("kendoDatePicker");


    var end = $("#FEC_VENCIMIENTO").css("width", "100%").kendoDatePicker({
        change: function (e) {
            var dt = e.sender;
            var value = dt.value();

            if (value === null) {
                value = kendo.parseDate(dt.element.val(), dt.options.parseFormats)
            }
            if (value < dt.min()) {
                dt.value(dt.min())
            }
            else if (value > dt.max()) {
                dt.value(dt.max())
            }

        }
    }).data("kendoDatePicker");


    $('#NOMBRE_INSTRUCTOR').typeahead({
        source: function (query, process) {
            if (query.length > 3) {
                return $.getJSON(
                '/CertificadoInstructor/ListarPersonal',
                { In_Criterio: query },
                function (data) {
                    var dato = [];
                    $.each(data.l_Autocomplete, function (index, item) {
                        dato.push({
                            NOMBRE_COMPLETO: item.NOMBRE_COMPLETO,
                            ID_PERSONA_NATURAL: item.ID_PERSONA_NATURAL,
                            NUMERO_DOCUMENTO: item.NUMERO_DOCUMENTO
                        });
                    });
                    return process(dato);

                });
            }
        },
        displayText: function (item) { return item.NOMBRE_COMPLETO; },
        updater: function (item) {

            $("#ID_INSTRUCTOR").val(item.ID_PERSONA_NATURAL);
            $("#NOMBRE_INSTRUCTOR").toggleDisable();
            return item.NOMBRE_COMPLETO;


        },
        //afterSelect: function (args) {
        //    //console.log($("#XID_PERSONAL_AERONAUTICO").val());
        //    console.log(args);
        //}
    });

    $("#btnSave").click(function () {

        if (validaDatos()) {
            if (validFecha()) {
                saveGeneral();
            }            
        }

    });

    $("#btnRefreshPersonal").click(function () {
        
        $("#ID_INSTRUCTOR").val(0);
        $("#NOMBRE_INSTRUCTOR").val('');        
        $("#NOMBRE_INSTRUCTOR").toggleEnable();
    });

    $("#btnBack").bind("click", function () {
        url = "/BandejaCertInstructor/Index";
        window.location = url;
    });

});

function validaDatos() {
    $(".valError").removeClass("valError");
    var objData = [];

    var flg = true;

    var totalFoto = document.getElementById("FILE_ARCHIVO_FOTO").files.length;

    if (totalFoto == 0) {
        flg = false;
        $("#FILE_ARCHIVO_FOTO").parents("span").addClass("valError");
        objData.push({ "FILE_ARCHIVO_FOTO": [{ ErrorMessage: "Debe ingresar la foto del instructor" }] })
        $("#FILE_ARCHIVO_FOTO").focus();
    }

    if ($("#NOMBRE_INSTRUCTOR").val() == "") {
        flg = false;
        $("#NOMBRE_INSTRUCTOR").parents("span").addClass("valError");
        objData.push({ "NOMBRE_INSTRUCTOR": [{ ErrorMessage: "Debe ingresar el nombre del instructor" }] })
        $("#NOMBRE_INSTRUCTOR").focus();
    }

    if ($("#ID_INSTRUCTOR").val() == "0" || $("#ID_INSTRUCTOR").val() == "") {
        flg = false;
        $("#NOMBRE_INSTRUCTOR").parents("span").addClass("valError");
        objData.push({ "NOMBRE_INSTRUCTOR": [{ ErrorMessage: "El nombre del instructor seleccionado no es el correcto" }] })
        $("#NOMBRE_INSTRUCTOR").focus();
    }
        
    if ($("#FEC_EXPEDICION").data("kendoDatePicker").value() == null) {
        flg = false;
        $("#FEC_EXPEDICION").parents("span").addClass("valError");
        objData.push({ "FEC_EXPEDICION": [{ ErrorMessage: "Debe ingresar una fecha de expedición" }] })
        $("#FEC_EXPEDICION").focus();
    }

    if ($("#FEC_VENCIMIENTO").data("kendoDatePicker").value() == null) {
        flg = false;
        $("#FEC_VENCIMIENTO").parents("span").addClass("valError");
        objData.push({ "FEC_VENCIMIENTO": [{ ErrorMessage: "Debe ingresar una fecha de vencimiento" }] })
        $("#FEC_VENCIMIENTO").focus();
    }

    
    if (flg) {
        $("#divError").hide();
    }
    else {
        $("#divError").html('<strong>No se puede grabar</strong><ul id="ulListaError"></ul>');
        errorAddJS("divError", "ulListaError", objData)
    }

    return flg;
}

function validFecha() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if ($("#FEC_EXPEDICION").data("kendoDatePicker").value() > $("#FEC_VENCIMIENTO").data("kendoDatePicker").value()) {
        flg = false;
        $("#FEC_VENCIMIENTO").parents("span").addClass("valError");
        objData.push({ "FEC_VENCIMIENTO": [{ ErrorMessage: "La fecha de vencimiento no debe ser menor que la fecha de expedición" }] })
    }

    if (flg) {
        $("#divError").hide();
    }
    else {
        $("#divError").html('<strong>No se puede grabar</strong><ul id="ulListaError"></ul>');
        errorAddJS("divError", "ulListaError", objData)
    }

    return flg;
}

function saveGeneral() {
    var xid_certificado_instructor = $("#XID_CERTIFICADO_INSTRUCTOR").val();
    var id_acronimo = $("#ID_ACRONIMO").val();
    var id_materia_avsec = $("#ID_MATERIA_AVSEC").val();
    var id_persona_natural = $("#ID_PERSONA_NATURAL").val();
    var id_cargo = $("#ID_CARGO").val();
    var id_instructor = $("#ID_INSTRUCTOR").val();
    var nombre_instructor = $("#NOMBRE_INSTRUCTOR").val();
    var fec_expedicion = $("#FEC_EXPEDICION").val();
    var fec_vencimiento = $("#FEC_VENCIMIENTO").val();
    var archivo_foto = $("#ARCHIVO_FOTO").val();
    var file_archivo_foto = $("#FILE_ARCHIVO_FOTO").get(0);

    var fileData = new FormData();
    fileData.append("XID_CERTIFICADO_INSTRUCTOR", xid_certificado_instructor);
    fileData.append("ID_ACRONIMO", id_acronimo);
    fileData.append("ID_MATERIA_AVSEC", id_materia_avsec);
    fileData.append("ID_PERSONA_NATURAL", id_persona_natural);
    fileData.append("ID_CARGO", id_cargo);
    fileData.append("ID_INSTRUCTOR", id_instructor);
    fileData.append("NOMBRE_INSTRUCTOR", nombre_instructor);
    fileData.append("FEC_EXPEDICION", fec_expedicion);
    fileData.append("FEC_VENCIMIENTO", fec_vencimiento);
    fileData.append("ARCHIVO_FOTO", archivo_foto);
    fileData.append("FILE_ARCHIVO_FOTO", file_archivo_foto.files[0]);

    $.ajax({
        type: "POST",
        dataType: "json",
        url: "/CertificadoInstructor/SaveCertificado",
        data: fileData,
        contentType: false,
        processData: false,
        beforeSend: function () {
            bloquoteObject();
        },
        success: function (data) {
            if (!data.Rpta) {
                desbloqObject();
                errorAddModelo("divError", "ulListaError", data.Errors);
                return;
            } else {

                bootbox.alert({
                    message: "<b>EL CERTIFICADO FUE GENERADO CON ÉXITO</b>",
                    callback: function () {
                        window.location = "/CertificadoInstructor/Index";
                    }
                })
            }

            desbloqObject();
        }
    });
}

function previewImage(event, output_id) {
    var reader = new FileReader();
    reader.onload = function () {
        var output = document.getElementById(output_id);
        output.src = reader.result;
    }
    reader.readAsDataURL(event.target.files[0]);
}