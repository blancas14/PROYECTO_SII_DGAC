$(function () {
    $('[data-toggle="tooltip"]').tooltip({
        container: 'body',
        boundary: 'window'
    });

    getGraficoGeneral();
    $(".clsYear").click(function () {
        $(this).toggleClass("clicked01");
        var selected = $(".clsYear.clicked01").map(function () {
            return $(this).data("id");
        }).get().join(",");

        $("#txtAnio").val(selected);

        getGraficoGeneral();
    });
        
    $(".clsEmpresa").click(function () {
        $(this).toggleClass("clicked01");
        var selected = $(".clsEmpresa.clicked01").map(function () {
            return $(this).data("id");
        }).get().join(",");

        $("#txtEmpresa").val(selected);

        getGraficoGeneral();
    });

    $(".clsAeropuerto").click(function () {
        $(this).toggleClass("clicked01");
        var selected = $(".clsAeropuerto.clicked01").map(function () {
            return $(this).data("id");
        }).get().join(",");

        $("#txtAeropuerto").val(selected);

        getGraficoGeneral();
    });

    //Select y Unselect
    $("#SelectAllAnio").click(function () {
        
        $(".clsYear").removeClass("clicked01").toggleClass("clicked01");

        var allIds = $(".clsYear").map(function () {
            return $(this).data("id");
        }).get().join(",");

        $("#txtAnio").val(allIds);

        getGraficoGeneral();
    });

    $("#UnselectAllAnio").click(function () {

        $(".clsYear").removeClass("clicked01");

        var allIds = "0"

        $("#txtAnio").val(allIds);

        getGraficoGeneral();
    });

    $("#SelectAllEmpresa").click(function () {

        $(".clsEmpresa").removeClass("clicked01").toggleClass("clicked01");

        var allIds = $(".clsEmpresa").map(function () {
            return $(this).data("id");
        }).get().join(",");

        $("#txtEmpresa").val(allIds);

        getGraficoGeneral();
    });

    $("#UnselectAllEmpresa").click(function () {

        $(".clsEmpresa").removeClass("clicked01");

        var allIds = "0"

        $("#txtEmpresa").val(allIds);

        getGraficoGeneral();
    });

    $("#SelectAllAeropuerto").click(function () {

        $(".clsAeropuerto").removeClass("clicked01").toggleClass("clicked01");

        var allIds = $(".clsAeropuerto").map(function () {
            return $(this).data("id");
        }).get().join(",");

        $("#txtAeropuerto").val(allIds);

        getGraficoGeneral();
    });

    $("#UnselectAllAeropuerto").click(function () {

        $(".clsAeropuerto").removeClass("clicked01");

        var allIds = "0"

        $("#txtAeropuerto").val(allIds);

        getGraficoGeneral();
    });


    $("#btnExportarTamanoAve").click(function () {
        
        var chartContainer = $("#divChartTamanoAve").get(0);
        kendo.drawing.drawDOM(chartContainer)
            .then(function (group) {
                kendo.drawing.pdf.saveAs(group, "Gráfico Análisis por Tamaño de Aves.pdf");
            });
    });

    $("#btnExportarAveObservada").click(function () {

        var chartContainer = $("#divChartAveObservada").get(0);
        kendo.drawing.drawDOM(chartContainer)
            .then(function (group) {
                kendo.drawing.pdf.saveAs(group, "Gráfico Análisis por Número de Aves Observadas.pdf");
            });
    });

    $("#btnExportarAveGolpeada").click(function () {

        var chartContainer = $("#divChartAveGolpeada").get(0);
        kendo.drawing.drawDOM(chartContainer)
            .then(function (group) {
                kendo.drawing.pdf.saveAs(group, "Gráfico Análisis por Número de Aves Golpeadas.pdf");
            });
    });

    $("#btnExportarEspecieAve").click(function () {

        var chartContainer = $("#divChartEspecieAve").get(0);
        kendo.drawing.drawDOM(chartContainer)
            .then(function (group) {
                kendo.drawing.pdf.saveAs(group, "Gráfico Análisis Especie de Aves.pdf");
            });
    });

    $("#btnRegresar").click(function () {
        url = "/GraficoSSPIbis/Index";
        window.location = url;

    });

});

function getGraficoGeneral() {
    $("#chartTamanoAve").html("");
    $("#chartAveObservada").html("");
    $("#chartAveGolpeada").html("");
    $("#chartEspecieAve").html("");
    $("#TOTAL").html("0");

    var objData = {
        XID_ANOS: $("#txtAnio").val(),
        XID_EMPRESAS: $("#txtEmpresa").val(),
        XID_AEROPUERTOS: $("#txtAeropuerto").val()
    };

    $.ajax({
        dataType: "json",
        url: "/GraficoSSPIbis/AjaxGeneralSucesoIbis",
        data: objData,
        beforeSend: function () {
            bloquoteObject();
        },
        success: function (data) {
            console.log(data);
            $("#chartTamanoAve").kendoChart({
                legend: {
                    position: "bottom",
                    visible: false,
                    labels: {
                        font: "10px Calibri"
                    }
                },
                seriesDefaults: {
                    type: "bar"
                },
                series: data.l_Objeto_Tamano_Ave,
                valueAxis: {
                    line: {
                        visible: true
                    },
                    minorGridLines: {
                        visible: false
                    },
                    labels: {
                        font: "10px Calibri",
                        format: "#"
                    }
                },
                categoryAxis: {
                    categories: data.l_Nombre_Tamano_Ave,
                    majorGridLines: {
                        visible: false
                    },
                    labels: {
                        font: "10px Calibri"
                    }
                },
                seriesColors: ["#D7E4BD"],
                tooltip: {
                    visible: true,
                    format: "{0}",
                    template: "#= value #"
                }
            });

            $("#chartAveObservada").kendoChart({
                legend: {
                    position: "bottom",
                    visible: false,
                    labels: {
                        font: "10px Calibri"
                    }
                },
                seriesDefaults: {
                    type: "bar"
                },
                series: data.l_Objeto_Ave_Observada,
                valueAxis: {
                    line: {
                        visible: true
                    },
                    minorGridLines: {
                        visible: false
                    },
                    labels: {
                        font: "10px Calibri",
                        format: "#"
                    }
                },
                categoryAxis: {
                    categories: data.l_Nombre_Ave_Observada,
                    majorGridLines: {
                        visible: false
                    },
                    labels: {
                        font: "10px Calibri"
                    }
                },
                seriesColors: ["#D7E4BD"],
                tooltip: {
                    visible: true,
                    format: "{0}",
                    template: "#= value #"
                }
            });

            $("#chartAveGolpeada").kendoChart({
                legend: {
                    position: "bottom",
                    visible: false,
                    labels: {
                        font: "10px Calibri"
                    }
                },
                seriesDefaults: {
                    type: "bar"
                },
                series: data.l_Objeto_Ave_Golpeada,
                valueAxis: {
                    line: {
                        visible: true
                    },
                    minorGridLines: {
                        visible: false
                    },
                    labels: {
                        font: "10px Calibri",
                        format: "#"
                    }
                },
                categoryAxis: {
                    categories: data.l_Nombre_Ave_Golpeada,
                    majorGridLines: {
                        visible: false
                    },
                    labels: {
                        font: "10px Calibri"
                    }
                },
                seriesColors: ["#D7E4BD"],
                tooltip: {
                    visible: true,
                    format: "{0}",
                    template: "#= value #"
                }
            });

            $("#chartEspecieAve").kendoChart({
                legend: {
                    position: "bottom",
                    visible: false,
                    labels: {
                        font: "10px Calibri"
                    }
                },
                seriesDefaults: {
                    type: "bar"
                },
                series: data.l_Objeto_Especie_Ave,
                valueAxis: {
                    line: {
                        visible: true
                    },
                    minorGridLines: {
                        visible: false
                    },
                    labels: {
                        font: "10px Calibri",
                        format: "#"
                    }
                },
                categoryAxis: {
                    categories: data.l_Nombre_Especie_Ave,
                    majorGridLines: {
                        visible: false
                    },
                    labels: {
                        font: "10px Calibri"
                    }
                },
                seriesColors: ["#D7E4BD"],
                tooltip: {
                    visible: true,
                    format: "{0}",
                    template: "#= value #"
                }
            });
            

            $("#TOTAL").html(data.TOTAL);         

            desbloqObject();
        },
        error: function (request, status, error) {
            console.log('error');
            desbloqObject();
        }
    });

}
