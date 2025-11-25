$(function () {
    $FRMSAVEBANCOPREGCOMLINGPVE = $("#frmSaveBancoPregComlingPve");

    $("#frmSaveBancoPregComlingPve").submit(function (e) {
        e.preventDefault();

        var validators = [
            { control: "AUDIO_ENUNCIADO", validators: ["required"] },
            { control: "PREGUNTA_1", validators: ["required"] },
            { control: "PUNTAJE", validators: ["required"] },
            { control: "TIEMPO_RESPUESTA", validators: ["required"] }
        ];

        var getJSON = function (name, rpta) {
            var obj = {
                ArrayOfT_GEND_OPCION_PARTE_PREGUNTA: {
                    T_GEND_OPCION_PARTE_PREGUNTA: []
                }
            };
            $('[name="' + name + '"]', $FRMSAVEBANCOPREGCOMLINGPVE).each(function (index, elm) {
                var option = {
                    ID_OPCION_PARTE_PREGUNTA: $(elm).data("val"),
                    DESCRIPCION: $(elm).val(),
                    FLG_RPTA_CORRECTA: $(elm).parent().find('[name="' + rpta + '"]').is(":checked") ? "1" : "0"
                };
                obj.ArrayOfT_GEND_OPCION_PARTE_PREGUNTA.T_GEND_OPCION_PARTE_PREGUNTA.push(option);
            });
            return JSON.stringify(obj);
        }

        if (validateInputs("frmSaveBancoPregComlingPve", validators)) {
            var formData = new FormData();
            formData.append("XID_BANCO_PREG_COMLING_PVE", $("#XID_BANCO_PREG_COMLING_PVE", this).val());
            formData.append("URL_AUDIO_ENUNCIADO", $("#URL_AUDIO_ENUNCIADO", this).val());
            formData.append("PREGUNTA_1", $("#PREGUNTA_1", this).val());
            formData.append("PREGUNTA_2", $("#PREGUNTA_2", this).val());
            formData.append("PREGUNTA_3", $("#PREGUNTA_3", this).val());
            formData.append("PREGUNTA_4", $("#PREGUNTA_4", this).val());
            formData.append("XML_OPCION_1", getJSON("XML_OPCION_1", "FLG_RPTA_CORRECTA_1"));
            formData.append("XML_OPCION_2", getJSON("XML_OPCION_2", "FLG_RPTA_CORRECTA_2"));
            formData.append("XML_OPCION_3", getJSON("XML_OPCION_3", "FLG_RPTA_CORRECTA_3"));
            formData.append("XML_OPCION_4", getJSON("XML_OPCION_4", "FLG_RPTA_CORRECTA_4"));
            formData.append("PUNTAJE", $("#PUNTAJE", this).val());
            formData.append("TIEMPO_RESPUESTA", $("#TIEMPO_RESPUESTA", this).val());
            formData.append("FLG_ESTADO", $("#FLG_ESTADO", this).is(":checked"));

            for (var pair of formData.entries()) {
                console.log(pair[0] + ', ' + pair[1]);
            }

            $.ajax({
                type: "POST",
                dataType: "json",
                url: "/PveBancoPregComling/AjaxSaveBancoPregComlingPve",
                processData: false,
                contentType: false,
                data: formData,
                beforeSend: function () {
                    bloquoteObject();
                },
                success: function (data) {
                    if (!data.Rpta) {
                        showErrorModelState("frmSaveBancoPregComlingPve", data.Errors);
                    } else {
                        buildGridBancoPregComlingPve();
                        $("#contenedor").modal("hide");
                    }
                    desbloqObject();
                }
            });
        }
    });
});