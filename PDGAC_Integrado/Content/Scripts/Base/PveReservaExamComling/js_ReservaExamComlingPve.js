$(function () {
    $FRMSAVERESERVAEXAMCOMLINGPVE = $("#frmSaveReservaExamComlingPve");

    $("#NOMBRE_COMPLETO", $FRMSAVERESERVAEXAMCOMLINGPVE).css("width", "100%").kendoAutoComplete({
        filter: "contains",
        dataTextField: "NOMBRE_COMPLETO",
        minLength: 3,
        dataSource: {
            type: "json",
            serverFiltering: true,
            transport: {
                read: "/PveReservaExamComling/AjaxSelectUsuarioPve",
                parameterMap: function (options, operation) {
                    return {
                        NOMBRE_COMPLETO: options.filter.filters[0].value
                    };
                }
            }
        },
        change: function (e) {
            var selectedValue = this.value();
            $("#XID_USUARIO_PVE", $FRMSAVERESERVAEXAMCOMLINGPVE).val("");
            $.each(this.dataSource.view(), function (index, item) {
                if (selectedValue.toUpperCase() == item.NOMBRE_COMPLETO.toUpperCase()) {
                    $("#XID_USUARIO_PVE", $FRMSAVERESERVAEXAMCOMLINGPVE).val(item.XID_USUARIO_PVE);
                }
            });
            if (!$("#XID_USUARIO_PVE", $FRMSAVERESERVAEXAMCOMLINGPVE).val()) {
                this.value("");
            }
        }
    });

    $("#XID_EVALUACION_PVE", $FRMSAVERESERVAEXAMCOMLINGPVE).css("width", "100%").kendoComboBox({
        filter: "contains",
        dataTextField: "DESCRIPCION",
        dataValueField: "XID_EVALUACION_PVE",
        change: function (e) {
            (this.select() == -1) && this.value("");
            $("#sectionCalendario").toggle(this.value() != "");
            $("#calendarReservaExamComlingPve").data("kendoCalendar").value(null);
            $("#calendarReservaExamComlingPve").data("kendoCalendar").trigger("change");
        }
    });

    $("#XID_PERSONA_JURIDICA", $FRMSAVERESERVAEXAMCOMLINGPVE).css("width", "100%").kendoComboBox({
        filter: "contains",
        dataTextField: "RAZON_SOCIAL",
        dataValueField: "XID_PERSONA_JURIDICA",
        change: function (e) {
            (this.select() == -1) && this.value("");
        }
    });

    $("#XID_TIPO_LICENCIA", $FRMSAVERESERVAEXAMCOMLINGPVE).css("width", "100%").kendoComboBox({
        filter: "contains",
        dataTextField: "DESCRIPCION_ESPANOL",
        dataValueField: "XID_TIPO_LICENCIA",
        change: function (e) {
            (this.select() == -1) && this.value("");
        }
    });

    buildCalendarReservaExamComlingPve();

    $("#frmSaveReservaExamComlingPve").submit(function (e) {
        e.preventDefault();

        var objData = {
            XID_USUARIO_PVE: $("#XID_USUARIO_PVE", this).val(),
            XID_TURNO_EXAMEN_PVE: $("#XID_TURNO_EXAMEN_PVE", this).val(),
            XID_EVALUACION_PVE: $("#XID_EVALUACION_PVE", this).val(),
            XID_PERSONA_JURIDICA: $("#XID_PERSONA_JURIDICA", this).val(),
            XID_TIPO_LICENCIA: $("#XID_TIPO_LICENCIA", this).val(),
            XFECHA_EVALUACION: $("#XFECHA_EVALUACION", this).val(),
        };

        $.ajax({
            type: "POST",
            dataType: "json",
            url: "/PveReservaExamComling/AjaxSaveReservaExamComlingPve",
            data: objData,
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {
                if (!data.Rpta) {
                    showErrorModelState("frmSaveReservaExamComlingPve", data.Errors);
                } else {
                    buildSchedulerReservaExamComlingPve();
                    $("#contenedor").modal("hide");
                }
                desbloqObject();
            }
        });
    });
});

function buildCalendarReservaExamComlingPve() {
    $("#calendarReservaExamComlingPve").html("");
    $("#calendarReservaExamComlingPve").css("width", "100%").kendoCalendar({
        min: new Date(),
        change: function (e) {
            $("#XID_TURNO_EXAMEN_PVE", $FRMSAVERESERVAEXAMCOMLINGPVE).val("");
            $("#XFECHA_EVALUACION", $FRMSAVERESERVAEXAMCOMLINGPVE).val(kendo.toString(this.value(), "dd/MM/yyyy"));
            buildListViewTurnoExamComlingPve();
        },
        navigate: function () {
            var calendar = $("#calendarReservaExamComlingPve").data("kendoCalendar");
            var isMonthView = calendar.view().name === "month";
            if (isMonthView) {
                var currentViewDate = calendar.current();
                var firstOfMonth = new Date(currentViewDate.getFullYear(), currentViewDate.getMonth(), 1);
                var dayOfWeek = firstOfMonth.getDay();
                var offset = (dayOfWeek === 0) ? 7 : dayOfWeek;
                var firstVisibleDate = new Date(firstOfMonth);
                firstVisibleDate.setDate(firstOfMonth.getDate() - offset);
                var lastVisibleDate = new Date(firstVisibleDate);
                lastVisibleDate.setDate(firstVisibleDate.getDate() + 41);
                var objData = {
                    StartDate: kendo.toString(firstVisibleDate, "dd/MM/yyyy"),
                    EndDate: kendo.toString(lastVisibleDate, "dd/MM/yyyy")
                };
                $.ajax({
                    type: "GET",
                    dataType: "json",
                    url: "/PveReservaExamComling/AjaxSelectProgramacionExamComlingPve",
                    data: objData,
                    beforeSend: function () {
                        bloquoteObject();
                    },
                    success: function (data) {
                        $("a.k-link", $FRMSAVERESERVAEXAMCOMLINGPVE).each(function () {
                            var strDate = $(this).attr("data-value");
                            if (strDate) {
                                var parts = strDate.split('/');
                                var year = parseInt(parts[0], 10);
                                var month = parseInt(parts[1], 10);
                                var day = parseInt(parts[2], 10);
                                var date = new Date(year, month, day);
                                var formatted = kendo.toString(date, "dd/MM/yyyy");
                                if (data.indexOf(formatted) === -1) {
                                    $(this)
                                        .closest("td")
                                        .addClass("k-state-disabled")
                                        .css("pointer-events", "none");
                                }
                            }
                        });
                        desbloqObject();
                    }
                });
            }
        }
    });
}

function buildListViewTurnoExamComlingPve() {
    $("#listViewTurnoExamComlingPve").html("");

    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                dataType: "json",
                url: "/PveReservaExamComling/AjaxSelectTurnoExamComlingPve"
            },
            parameterMap: function (options, operation) {
                return {
                    XFECHA_EVALUACION: $("#XFECHA_EVALUACION", $FRMSAVERESERVAEXAMCOMLINGPVE).val(),
                    XID_EVALUACION_PVE: $("#XID_EVALUACION_PVE", $FRMSAVERESERVAEXAMCOMLINGPVE).val()
                };
            }
        }
    });

    $("#listViewTurnoExamComlingPve").kendoListView({
        dataSource: dataSource,
        selectable: true,
        template: '<div class="list-group-item">#: HORA_INICIAL # <span class="badge">#: CAPACIDAD #</span></div>',
        change: function (e) {
            var selected = e.sender.select();
            var index = $(selected[0]).index();
            var dataItem = e.sender.dataSource.view()[index];
            $("#XID_TURNO_EXAMEN_PVE").val(dataItem && dataItem.XID_TURNO_EXAMEN_PVE);
        }
    });
}