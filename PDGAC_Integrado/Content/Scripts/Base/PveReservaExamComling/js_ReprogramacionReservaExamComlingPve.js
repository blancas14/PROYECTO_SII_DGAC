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

            !$("#XID_USUARIO_PVE", $FRMSAVERESERVAEXAMCOMLINGPVE).val() && this.value("");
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
            XID_EVALUACION_PVE: $("#XID_EVALUACION_PVE", this).data("kendoComboBox").value(),
            XID_PERSONA_JURIDICA: $("#XID_PERSONA_JURIDICA", this).data("kendoComboBox").value(),
            XID_TIPO_LICENCIA: $("#XID_TIPO_LICENCIA", this).data("kendoComboBox").value(),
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

function buildCalendarReservaExamComlingPves() {
    $("#calendarReservaExamComlingPve").html("");

    $("#calendarReservaExamComlingPve").css("width", "100%").kendoCalendar({
        min: new Date(),
        change: function (e) {
            $("#XID_TURNO_EXAMEN_PVE", $FRMSAVERESERVAEXAMCOMLINGPVE).val("");
            $("#XFECHA_EVALUACION", $FRMSAVERESERVAEXAMCOMLINGPVE).val(kendo.toString(this.value(), "dd/MM/yyyy"));
            buildListViewTurnoExamComlingPve();
        }
    });
}

function buildCalendarReservaExamComlingPve() {
    $("#calendarReservaExamComlingPve").html("");

    $.ajax({
        url: "/PveDiaHoraExamComling/AjaxSelectDiaHoraExamComlingPve",
        type: 'GET',
        dataType: 'json',
        success: function (fechasHabilitadas) {
            
            const diasHabilitados = fechasHabilitadas.map(function (fecha) {
                const partes = fecha.split('/');
                const dia = parseInt(partes[0], 10);
                const mes = parseInt(partes[1], 10) - 1;
                const anio = parseInt(partes[2], 10);
                return new Date(anio, mes, dia);
            });

            
            function disableUnavailableDates() {
                const dates = $("#calendarReservaExamComlingPve").find(".k-link");

                dates.each(function () {
                    const dateElement = $(this);
                    const titleValue = dateElement.attr("title");

                    if (!titleValue) {
                        return;
                    }

                    const regex = /(\d{2}) de (\w+) de (\d{4})/;
                    const match = titleValue.match(regex);

                    if (match) {
                        const dia = parseInt(match[1], 10);
                        const mesTexto = match[2].toLowerCase();
                        const anio = parseInt(match[3], 10);

                        const meses = {
                            enero: 0, febrero: 1, marzo: 2, abril: 3, mayo: 4, junio: 5,
                            julio: 6, agosto: 7, septiembre: 8, octubre: 9, noviembre: 10, diciembre: 11
                        };
                        const mes = meses[mesTexto];

                        if (mes !== undefined) {
                            const validDate = new Date(anio, mes, dia);
                            
                            const isHabilitada = diasHabilitados.some(function (fechaHabilitada) {
                                return fechaHabilitada.getTime() === validDate.getTime();
                            });

                            if (!isHabilitada) {
                                const tdElement = dateElement.closest('td');
                                tdElement.addClass("k-state-disabled");
                                dateElement.addClass("k-state-disabled");
                                tdElement.css('pointer-events', 'none');
                            }
                        } 
                    }
                });
            }


            const calendario = $("#calendarReservaExamComlingPve").css("width", "100%").kendoCalendar({
                min: new Date(), 
                change: function (e) {
                    $("#XID_TURNO_EXAMEN_PVE", $FRMSAVERESERVAEXAMCOMLINGPVE).val("");
                    $("#XFECHA_EVALUACION", $FRMSAVERESERVAEXAMCOMLINGPVE).val(kendo.toString(this.value(), "dd/MM/yyyy"));
                    buildListViewTurnoExamComlingPve();
                },
                navigate: function () {
                    disableUnavailableDates();
                }
            }).data("kendoCalendar");


            
            disableUnavailableDates();





        },
        error: function (xhr, status, error) {
            console.error("Error al obtener los días habilitados:", error);
        }
    });
}



function buildListViewTurnoExamComlingPve() {
    $("#listViewTurnoExamComlingPve").html("");

    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                dataType: "json",
                url: "/PveReservaExamComling/AjaxSelectCupoExamComlingPve"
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