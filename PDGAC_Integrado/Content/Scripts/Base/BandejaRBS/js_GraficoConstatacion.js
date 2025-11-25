$(function () {

    $("#tabs a").on("click", function (e) {
        e.preventDefault();

        bloquoteModal();

        var url = $(this).attr('data-url');
        $(location).attr("href", url);

        desbloqModal();

    });

    getGraficoGeneral();

    $("#btnBack").bind("click", function () {
        url = "/BandejaRBS/Index";
        window.location = url;
    });


});



function getGraficoGeneral() {
    $("#chartEstado").html("");

    var Index = $("#XID_VIGILANCIA_RBS").val();
    console.log(Index);

    $.ajax({
        dataType: "json",
        url: "/BandejaRBS/AjaxGraficoConstatacion",
        data: { Index: Index },
        beforeSend: function () {
            bloquoteObject();
        },
        success: function (data) {
            console.log(data);
            var dataResultadoEstado = data.ResultadoEstado;
            var dataResultadoPeligro = data.ResultadoPeligro;
            var dataResultadoTipoPeligro = data.ResultadoTipoPeligro;

            $("#chartEstado").kendoChart({
                
                legend: {
                    position: "bottom",
                    visible: false,
                    labels: {
                        font: "11px Calibri"
                    }
                },
                series: [{
                    type: "bar",
                    data: dataResultadoEstado,
                    field: "TOTAL",
                    categoryField: "DESCRIPCION",
                    colorField: "COLOR"
                }],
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
                    }
                },
                categoryAxis: {
                    categories: dataResultadoEstado.map(function (item) { return item.DESCRIPCION; }),
                    lmajorGridLines: {
                        visible: false
                    },
                    labels: {
                        font: "9px Calibri"
                    }
                },
                tooltip: {
                    visible: true,
                    format: "{0}",
                    template: "#= category #: #= value #"
                }
            });

            $("#chartPeligro").kendoChart({

                legend: {
                    position: "bottom",
                    visible: false,
                    labels: {
                        font: "11px Calibri"
                    }
                },
                series: [{
                    type: "column",
                    data: dataResultadoPeligro,
                    field: "TOTAL",
                    categoryField: "CODIGO",
                    colorField: "COLOR"
                }],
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
                    }
                },
                categoryAxis: {
                    categories: dataResultadoEstado.map(function (item) { return item.DESCRIPCION; }),
                    lmajorGridLines: {
                        visible: false
                    },
                    labels: {
                        font: "11px Calibri",
                        rotation: 90
                    }
                },
                tooltip: {
                    visible: true,
                    format: "{0}",
                    template: "#= category #: #= value #<br/>#= dataItem.TEXTO #" 
                }
            });

            $("#chartTipoPeligro").kendoChart({

                legend: {
                    position: "bottom",
                    visible: false,
                    labels: {
                        font: "11px Calibri"
                    }
                },
                series: [{
                    type: "bar",
                    data: dataResultadoTipoPeligro,
                    field: "TOTAL",
                    categoryField: "ABREVIATURA",
                    colorField: "COLOR"
                }],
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
                    }
                },
                categoryAxis: {
                    categories: dataResultadoEstado.map(function (item) { return item.DESCRIPCION; }),
                    lmajorGridLines: {
                        visible: false
                    },
                    labels: {
                        font: "9px Calibri"
                    }
                },
                tooltip: {
                    visible: true,
                    format: "{0}",
                    template: "#= category #: #= value #"
                }
            });
            

            desbloqObject();
        },
        error: function (request, status, error) {
            console.log('error');
            desbloqObject();
        }
    });

}