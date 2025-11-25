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

    $(".clsFaseVuelo").click(function () {
        $(this).toggleClass("clicked01");
        var selected = $(".clsFaseVuelo.clicked01").map(function () {
            return $(this).data("id");
        }).get().join(",");

        $("#txtFaseVuelo").val(selected);

        getGraficoGeneral();
    });

    $(".clsAta").click(function () {
        $(this).toggleClass("clicked01");
        var selected = $(".clsAta.clicked01").map(function () {
            return $(this).data("id");
        }).get().join(",");

        $("#txtCodigoAta").val(selected);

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

    $("#SelectAllAta").click(function () {

        $(".clsAta").removeClass("clicked01").toggleClass("clicked01");

        var allIds = $(".clsAta").map(function () {
            return $(this).data("id");
        }).get().join(",");

        $("#txtCodigoAta").val(allIds);

        getGraficoGeneral();
    });

    $("#UnselectAllAta").click(function () {

        $(".clsAta").removeClass("clicked01");

        var allIds = "0"

        $("#txtCodigoAta").val(allIds);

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

    $("#btnExportarCodigoAta").click(function () {

        var chartContainer = $("#divChartCodigoAta").get(0);
        kendo.drawing.drawDOM(chartContainer)
            .then(function (group) {
                kendo.drawing.pdf.saveAs(group, "Gráfico Análisis por Código ATA.pdf");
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
        url = "/GraficoSSPIds/IndexIdsOps";
        window.location = url;

    });

});

function getGraficoGeneral() {
    $("#chartFaseVuelo").html("");
    $("#chartCodigoAta").html("");
    $("#chartAnioTipoSuceso").html("");
    $("#TOTAL").html("0");

    var objData = {
        ID_GIRO: $("#txtGiro").val(),
        XID_ANOS: $("#txtAnio").val(),
        XID_EMPRESAS: $("#txtEmpresa").val(),
        XID_FASE_VUELOS: $("#txtFaseVuelo").val(),
        XID_CODIGO_ATAS: $("#txtCodigoAta").val(),
        XID_TITULOS_SUCESOS: $("#txtTituloSuceso").val()
    };

    $.ajax({
        dataType: "json",
        url: "/GraficoSSPIds/AjaxGeneralSucesoIds",
        data: objData,
        beforeSend: function () {
            bloquoteObject();
        },
        success: function (data) {
            //console.log(data);
            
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

            $("#chartCodigoAta").kendoChart({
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
                series: data.l_Objeto_Codigo_Ata,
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
                    categories: data.l_Nombre_Codigo_Ata,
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
