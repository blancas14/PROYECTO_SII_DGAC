$(function () {
    $FRMSAVEACTIVIDADINFORME = $("#frmSaveActividadInforme");

    var firstDayOfMonth = kendo.parseDate($("#XFECHA_INFORME_INICIO", $FRMSAVEACTIVIDADINFORME).val(), "dd/MM/yyyy");
    var lastDayOfMonth = kendo.parseDate($("#XFECHA_INFORME_FINAL", $FRMSAVEACTIVIDADINFORME).val(), "dd/MM/yyyy");

    var start = $("#XFECHA_PROGRAMA_INICIO", $FRMSAVEACTIVIDADINFORME).css("width", "100%").kendoDatePicker({
        min: firstDayOfMonth,
        max: lastDayOfMonth,
        change: function () {
            var startDate = start.value();
            var endDate = end.value();

            if (startDate) {
                startDate = new Date(startDate);
                startDate.setDate(startDate.getDate());
                end.min(startDate);
            } else if (endDate) {
                start.max(new Date(endDate));
            } else {
                endDate = new Date();
                start.max(endDate);
                end.min(endDate);
            }
        }
    }).data("kendoDatePicker");

    var end = $("#XFECHA_PROGRAMA_FINAL", $FRMSAVEACTIVIDADINFORME).css("width", "100%").kendoDatePicker({
        max: lastDayOfMonth,
        change: function () {
            var endDate = end.value();
            var startDate = start.value();

            if (endDate) {
                endDate = new Date(endDate);
                endDate.setDate(endDate.getDate());
                start.max(endDate);
            } else if (startDate) {
                end.min(new Date(startDate));
            } else {
                endDate = new Date();
                start.max(endDate);
                end.min(endDate);
            }
        }
    }).data("kendoDatePicker");

    $("#XFECHA_CUMPLIDO", $FRMSAVEACTIVIDADINFORME).css("width", "100%").kendoDatePicker({
        min: firstDayOfMonth,
        max: lastDayOfMonth,
        change: cumplimiento
    });

    $("#ID_EST_ACTIVIDAD_OACI", $FRMSAVEACTIVIDADINFORME).css("width", "100%").kendoDropDownList({
        change: cumplimiento
    });

    $("#XID_EVIDENCIA_OACI", $FRMSAVEACTIVIDADINFORME).css("width", "100%").kendoDropDownList({
        change: function (e) {
            cumplimiento();
            evidencia();
        }
    });

    $("#COMENTARIO").on("input propertychange", function (e) {
        cumplimiento();
    });

    cumplimiento();
    evidencia();

    $("#frmSaveActividadInforme").submit(function (e) {
        e.preventDefault();

        var objData = {
            XID_ACTIVIDAD_INFORME: $("#XID_ACTIVIDAD_INFORME", this).val(),
            XID_INFORME_OACI: $("#XID_INFORME_OACI", this).val(),
            XID_TRABAJADOR: $("#XID_TRABAJADOR", this).val(),
            ID_EST_ACTIVIDAD_OACI: $("#ID_EST_ACTIVIDAD_OACI", this).intVal(),
            XID_EVIDENCIA_OACI: $("#XID_EVIDENCIA_OACI", this).val(),
            ACTIVIDAD: $("#ACTIVIDAD", this).val(),
            ENTREGABLE: $("#ENTREGABLE", this).val(),
            XFECHA_PROGRAMA_INICIO: $("#XFECHA_PROGRAMA_INICIO", this).val(),
            XFECHA_PROGRAMA_FINAL: $("#XFECHA_PROGRAMA_FINAL", this).val(),
            XFECHA_CUMPLIDO: $("#XFECHA_CUMPLIDO", this).val(),
            EVIDENCIA: $("#EVIDENCIA", this).val(),
            COMENTARIO: $("#COMENTARIO", this).val()
        };

        if (validate()) {
            $.ajax({
                type: "POST",
                dataType: "json",
                url: "/BandejaInformeOACI/AjaxSaveActividadInforme",
                data: objData,
                beforeSend: function () {
                    bloquoteObject();
                },
                success: function (data) {
                    if (!data.Rpta) {
                        showErrorModelState("frmSaveActividadInforme", data.Errors);
                    } else {
                        buildGridActividadInforme();
                        $("#contenedor").modal("hide");
                    }
                    desbloqObject();
                }
            });
        }
    });
});

function cumplimiento() {
    if (!$("#XFECHA_CUMPLIDO", $FRMSAVEACTIVIDADINFORME).val() && !$("#ID_EST_ACTIVIDAD_OACI", $FRMSAVEACTIVIDADINFORME).intVal()
        && !$("#XID_EVIDENCIA_OACI", $FRMSAVEACTIVIDADINFORME).val() && $("#COMENTARIO", $FRMSAVEACTIVIDADINFORME).isTrulyEmpty()) {
        $("#cumplimiento").find("label").removeClass("asterisco");
        $("#cumplimiento").find(".form-group").removeClass("has-error");
    } else {
        $("#cumplimiento").find("label").addClass("asterisco");
    }
}

function evidencia() {
    if ($("#XID_EVIDENCIA_OACI option:selected", $FRMSAVEACTIVIDADINFORME).text() == "OTRA EVIDENCIA") {
        $("#EVIDENCIA", $FRMSAVEACTIVIDADINFORME).closest("div").show();
    } else {
        $("#EVIDENCIA", $FRMSAVEACTIVIDADINFORME).closest("div").hide();
    }
}

function validate() {
    if (!$("#XFECHA_CUMPLIDO", $FRMSAVEACTIVIDADINFORME).val() && !$("#ID_EST_ACTIVIDAD_OACI", $FRMSAVEACTIVIDADINFORME).intVal()
        && !$("#XID_EVIDENCIA_OACI", $FRMSAVEACTIVIDADINFORME).val() && $("#COMENTARIO", $FRMSAVEACTIVIDADINFORME).isTrulyEmpty()) {
        return true;
    } 
    var validators = [
        { control: "ID_EST_ACTIVIDAD_OACI", validators: ["required"] },
        { control: "XID_EVIDENCIA_OACI", validators: ["required"] },
        { control: "ACTIVIDAD", validators: ["required"] },
        { control: "ENTREGABLE", validators: ["required"] },
        { control: "XFECHA_PROGRAMA_INICIO", validators: ["required"] },
        { control: "XFECHA_PROGRAMA_FINAL", validators: ["required"] },
        { control: "XFECHA_CUMPLIDO", validators: ["required"] },
        {
            control: "EVIDENCIA", validators: [function (value, errorData) {
                if ($("#XID_EVIDENCIA_OACI option:selected", $FRMSAVEACTIVIDADINFORME).text() == "OTRA EVIDENCIA" && $.trim(value) == "") {
                    errorData.push({ ErrorMessage: "El campo Medio utilizado / Evidencia es obligatorio." });
                }
            }] },
        { control: "COMENTARIO", validators: ["required"] },
    ];
    return validateInputs("frmSaveActividadInforme", validators);
}