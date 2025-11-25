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

    $(".clsFaseVuelo").click(function () {
        $(this).toggleClass("clicked01");
        var selected = $(".clsFaseVuelo.clicked01").map(function () {
            return $(this).data("id");
        }).get().join(",");

        $("#txtFaseVuelo").val(selected);

        getGraficoGeneral();
    });

    $(".clsTipoServicio").click(function () {
        $(this).toggleClass("clicked01");
        var selected = $(".clsTipoServicio.clicked01").map(function () {
            return $(this).data("id");
        }).get().join(",");

        $("#txtTipoServicio").val(selected);

        getGraficoGeneral();
    });

    $(".clsSuceso").click(function () {
        $(this).toggleClass("clicked01");
        var selected = $(".clsSuceso.clicked01").map(function () {
            return $(this).data("id");
        }).get().join(",");

        $("#txtTituloSuceso").val(selected);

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

    $("#SelectAllFaseVuelo").click(function () {

        $(".clsFaseVuelo").removeClass("clicked01").toggleClass("clicked01");

        var allIds = $(".clsFaseVuelo").map(function () {
            return $(this).data("id");
        }).get().join(",");

        $("#txtFaseVuelo").val(allIds);

        getGraficoGeneral();
    });

    $("#UnselectAllFaseVuelo").click(function () {

        $(".clsFaseVuelo").removeClass("clicked01");

        var allIds = "0"

        $("#txtFaseVuelo").val(allIds);

        getGraficoGeneral();
    });

    $("#SelectAllTipoServicio").click(function () {

        $(".clsTipoServicio").removeClass("clicked01").toggleClass("clicked01");

        var allIds = $(".clsTipoServicio").map(function () {
            return $(this).data("id");
        }).get().join(",");

        $("#txtTipoServicio").val(allIds);

        getGraficoGeneral();
    });

    $("#UnselectAllTipoServicio").click(function () {

        $(".clsTipoServicio").removeClass("clicked01");

        var allIds = "0"

        $("#txtTipoServicio").val(allIds);

        getGraficoGeneral();
    });

    $("#SelectAllSuceso").click(function () {

        $(".clsSuceso").removeClass("clicked01").toggleClass("clicked01");

        var allIds = $(".clsSuceso").map(function () {
            return $(this).data("id");
        }).get().join(",");

        $("#txtTituloSuceso").val(allIds);

        getGraficoGeneral();
    });

    $("#UnselectAllSuceso").click(function () {

        $(".clsSuceso").removeClass("clicked01");

        var allIds = "0"

        $("#txtTituloSuceso").val(allIds);

        getGraficoGeneral();
    });



    $("#btnExportarFaseVuelo").click(function () {
        
        var chartContainer = $("#divChartFaseVuelo").get(0);
        kendo.drawing.drawDOM(chartContainer)
            .then(function (group) {
                kendo.drawing.pdf.saveAs(group, "Gráfico Análisis por Fase de Vuelo.pdf");
            });
    });

    $("#btnExportarTipoServicio").click(function () {

        var chartContainer = $("#divChartTipoServicio").get(0);
        kendo.drawing.drawDOM(chartContainer)
            .then(function (group) {
                kendo.drawing.pdf.saveAs(group, "Gráfico Análisis por Tipo de Servicio.pdf");
            });
    });

    
    $("#btnExportarAnioTipoSuceso").click(function () {

        var chartContainer = $("#divChartAnioTipoSuceso").get(0);
        kendo.drawing.drawDOM(chartContainer)
            .then(function (group) {
                kendo.drawing.pdf.saveAs(group, "Gráfico Análisis Año y Suceso.pdf");
            });
    });

    $("#btnRegresar").click(function () {
        url = "/GraficoSSPOps/Index";
        window.location = url;

    });

});

function getGraficoGeneral() {
    $("#chartFaseVuelo").html("");
    $("#chartTipoServicio").html("");
    $("#chartAnioTipoSuceso").html("");    
    $("#TOTAL").html("0");

    var objData = {
        XID_ANOS: $("#txtAnio").val(),
        XID_EMPRESAS: $("#txtEmpresa").val(),
        XID_AEROPUERTOS: $("#txtAeropuerto").val(),
        XID_FASE_VUELOS: $("#txtFaseVuelo").val(),
        XID_TIPO_SERVICIOS: $("#txtTipoServicio").val(),
        XID_TITULOS_SUCESOS: $("#txtTituloSuceso").val()
    };

    $.ajax({
        dataType: "json",
        url: "/GraficoSSPOps/AjaxGeneralSucesoOps",
        data: objData,
        beforeSend: function () {
            bloquoteObject();
        },
        success: function (data) {

            $("#chartFaseVuelo").kendoChart({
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
                series: data.l_Objeto_Fase_Vuelo,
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
                    categories: data.l_Nombre_Fase_Vuelo,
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
            
            $("#chartTipoServicio").kendoChart({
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
                series: data.l_Objeto_Tipo_Servicio,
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
                    categories: data.l_Nombre_Tipo_Servicio,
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

            var maxValue = Math.max.apply(Math, data.l_Objeto_Ano.map(function (series) {
                return Math.max.apply(Math, series.data);
            }));
            maxValue += 1;

            var majorUnit = Math.ceil(maxValue / 10);
            maxValue += majorUnit;

            $("#chartAnioTipoSuceso").kendoChart({
                legend: {
                    position: "bottom",
                    labels: {
                        font: "11px Calibri"
                    }
                },
                seriesDefaults: {
                    type: "line"
                },
                series: data.l_Objeto_Ano,
                valueAxis: {
                    line: {
                        visible: true
                    },
                    minorGridLines: {
                        visible: false
                    },
                    labels: {
                        font: "11px Calibri",
                        format: "#"
                    },
                    max: maxValue,
                    majorUnit: majorUnit
                },
                categoryAxis: {
                    categories: data.l_Nombres_Ano,
                    majorGridLines: {
                        visible: false
                    },
                    labels: {
                        font: "11px Calibri",
                        rotation: -90
                    }
                },
                tooltip: {
                    visible: true,
                    shared: true,
                    format: "{0}"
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
