$(function () {
    $("#frmSaveFile").submit(function (e) {
        e.preventDefault();
        var width = $("#WIDTH", this).val();
        var height = $("#HEIGHT", this).val();

        var $img = $(".thumbnail img", this);

        if (width && width != 0) {
            $img.attr("width", width);
        } else {
            $img.removeAttr("width");
        }

        if (height && height != 0) {
            $img.attr("height", height);
        } else {
            $img.removeAttr("height");
        }

        var editor = $("#" + $img.data("target")).data("kendoEditor");

        editor.paste($img[0].outerHTML);

        $("#contenedor2").modal("hide");
    });
});