
$(".kComboBox").css("width", "100%").kendoComboBox({
    dataTextField: "text",
    dataValueField: "value",
    placeholder: "[SELECCIONE]",
    filter: "contains",
    change: function () {
        var cmb = this;
        if (cmb.selectedIndex < 0) {
            cmb.value('');
        }
    },
});


$("#btnSavePanel").bind("click", function () {

    var formData = new FormData(document.getElementById("PANEL"));

    var totalFileFoto = document.getElementById("avatar_foto").files.length;

    for (var i = 0; i < totalFileFoto; i++) {
        var file = document.getElementById("avatar_foto").files[i];
        formData.append("Foto_Adjunto", file);
    }

    $.ajax({
        type: 'POST',
        url: "/ListPanel/SavePanel",
        data: formData,
        dataType: "json",
        contentType: false,
        processData: false,
        beforeSend: function () {
            bloquoteObject();
        },
        success: function (data) {
            if (!data.rpta) {
                errorAddModelo("divErrorPanel", "ulListaErrorPanel", data.errores);
            } else {
                $(location).attr("href", "/ListPanel/Index");
            }
            desbloqObject();
        }
    });

});


var maxLength = 100;
$('#DESCRIPCION_ESPANOL').keyup(function () {
    var length = $(this).val().length;
    var length = maxLength - length;
    $('#char_ES').text(length + ' caracteres restantes');
});

var maxLength = 100;
$('#DESCRIPCION_INGLES').keyup(function () {
    var length = $(this).val().length;
    var length = maxLength - length;
    $('#char_EN').text(length + ' caracteres restantes');
});
