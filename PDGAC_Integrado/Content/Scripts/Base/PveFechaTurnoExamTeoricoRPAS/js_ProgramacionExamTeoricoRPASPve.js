$(function () {
    $FRMSAVEPROGRAMACIONEXAMTEORICORPASPVE = $("#frmSaveProgramacionExamTeoricoRPASPve");

    buildListViewTurnoExamTeoricoRPASPve();

    var start = $("#XFECHA_EVALUACION_DESDE").css("width", "100%").kendoDatePicker({
        min: new Date(),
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

    var end = $("#XFECHA_EVALUACION_HASTA").css("width", "100%").kendoDatePicker({
        min: new Date(),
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

    start.max(end.value());
    end.min(start.value());

    $("#frmSaveProgramacionExamTeoricoRPASPve").submit(function (e) {
        e.preventDefault();
        var listView = $("#listViewTurnoExamTeoricoRPASPve").data("kendoListView");
        var formData = new FormData;
        formData.append("XFECHA_EVALUACION_DESDE", $("#XFECHA_EVALUACION_DESDE", this).val());
        formData.append("XFECHA_EVALUACION_HASTA", $("#XFECHA_EVALUACION_HASTA", this).val());
        $.each(listView.select(), function (key, element) {
            var dataItem = listView.dataItem(element);
            formData.append("XIDS_TURNO_EXAMEN_PVE", dataItem.XID_TURNO_EXAMEN_PVE);
        });
        $.ajax({
            type: "POST",
            dataType: "json",
            url: "/PveFechaTurnoExamTeoricoRPAS/AjaxSaveProgramacionExamTeoricoRPASPve",
            contentType: false,
            processData: false,
            data: formData,
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {
                if (!data.Rpta) {
                    showErrorModelState("frmSaveProgramacionExamTeoricoRPASPve", data.Errors);
                } else {
                    buildSchedulerFechaTurnoExamTeoricoRPASPve();
                    $("#contenedor").modal("hide");
                }
                desbloqObject();
            }
        });
    });
});

function buildListViewTurnoExamTeoricoRPASPve() {
    $("#listViewTurnoExamTeoricoRPASPve").html("");

    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                dataType: "json",
                url: "/PveFechaTurnoExamTeoricoRPAS/AjaxSelectTurnoExamTeoricoRPASPve"
            }
        }
    });

    $("#listViewTurnoExamTeoricoRPASPve").kendoListView({
        dataSource: dataSource,
        selectable: "multiple",
        template: '<div class="list-group-item"><input class="k-checkbox" type="checkbox" name="XID_TURNO_EXAMEN_PVE" />#: HORA_INICIAL #</div>',
        change: function (e) {
            $(".k-checkbox", $FRMSAVEPROGRAMACIONEXAMTEORICORPASPVE).prop("checked", false);
            $(".k-state-selected", $FRMSAVEPROGRAMACIONEXAMTEORICORPASPVE).each(function (index, item) {
                $(item).find(".k-checkbox").prop("checked", true);
            });
        },
        dataBound: function () {
            $(".k-checkbox", $FRMSAVEPROGRAMACIONEXAMTEORICORPASPVE).click(function (e) {
                if ($(this).is(":checked")) {
                    $("#listViewTurnoExamTeoricoRPASPve").data("kendoListView").select($(this).closest(".list-group-item"))
                } else {
                    $(this).closest(".list-group-item").removeClass("k-state-selected")
                }
            })
        }
    });
}