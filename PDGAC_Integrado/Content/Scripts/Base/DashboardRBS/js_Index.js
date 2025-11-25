$(function () {

    $("#tabs a").on("click", function (e) {
        e.preventDefault();

        bloquoteModal();

        var url = $(this).attr('data-url');
        $(location).attr("href", url);

        desbloqModal();

    });

    getGraficoGeneral();

    $(".clsAnio").click(function () {
        $(this).toggleClass("clicked01");
        var selected = $(".clsAnio.clicked01").map(function () {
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

    $(".clsTipoPeligro").click(function () {
        $(this).toggleClass("clicked01");
        var selected = $(".clsTipoPeligro.clicked01").map(function () {
            return $(this).data("id");
        }).get().join(",");

        $("#txtTipoPeligro").val(selected);

        getGraficoGeneral();
    });

    $(".clsEstadoIDR").click(function () {
        $(this).toggleClass("clicked01");
        var selected = $(".clsEstadoIDR.clicked01").map(function () {
            return $(this).data("id");
        }).get().join(",");

        $("#txtEstadoIDR").val(selected);

        getGraficoGeneral();
    });

    $(".clsPeligro").click(function () {
        $(this).toggleClass("clicked01");
        var selected = $(".clsPeligro.clicked01").map(function () {
            return $(this).data("id");
        }).get().join(",");

        $("#txtPeligro").val(selected);

        getGraficoGeneral();
    });

    $("#SelectAllAnio").click(function () {

        $(".clsAnio").removeClass("clicked01").toggleClass("clicked01");

        var allIds = $(".clsAnio").map(function () {
            return $(this).data("id");
        }).get().join(",");

        $("#txtAnio").val(allIds);

        getGraficoGeneral();
    });

    $("#UnselectAllAnio").click(function () {

        $(".clsAnio").removeClass("clicked01");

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

    $("#SelectAllTipoPeligro").click(function () {

        $(".clsTipoPeligro").removeClass("clicked01").toggleClass("clicked01");

        var allIds = $(".clsTipoPeligro").map(function () {
            return $(this).data("id");
        }).get().join(",");

        $("#txtTipoPeligro").val(allIds);

        getGraficoGeneral();
    });

    $("#UnselectAllTipoPeligro").click(function () {

        $(".clsTipoPeligro").removeClass("clicked01");

        var allIds = "0"

        $("#txtTipoPeligro").val(allIds);

        getGraficoGeneral();
    });

    $("#SelectAllEstadoIDR").click(function () {

        $(".clsEstadoIDR").removeClass("clicked01").toggleClass("clicked01");

        var allIds = $(".clsEstadoIDR").map(function () {
            return $(this).data("id");
        }).get().join(",");

        $("#txtEstadoIDR").val(allIds);

        getGraficoGeneral();
    });

    $("#UnselectAllEstadoIDR").click(function () {

        $(".clsEstadoIDR").removeClass("clicked01");

        var allIds = "0"

        $("#txtEstadoIDR").val(allIds);

        getGraficoGeneral();
    });

    $("#SelectAllPeligro").click(function () {

        $(".clsPeligro").removeClass("clicked01").toggleClass("clicked01");

        var allIds = $(".clsPeligro").map(function () {
            return $(this).data("id");
        }).get().join(",");

        $("#txtPeligro").val(allIds);

        getGraficoGeneral();
    });

    $("#UnselectAllPeligro").click(function () {

        $(".clsPeligro").removeClass("clicked01");

        var allIds = "0"

        $("#txtPeligro").val(allIds);

        getGraficoGeneral();
    });

    $("#btnBack").bind("click", function () {
        url = "/BandejaRBS/Index";
        window.location = url;
    });


});



function getGraficoGeneral() {
    $("#chartEstado").html("");

    var objData = {
        XID_ANOS: $("#txtAnio").val(),
        XID_EMPRESAS: $("#txtEmpresa").val(),
        XID_TIPO_PELIGRO_RBS: $("#txtTipoPeligro").val(),
        XID_ESTADO_RBS: $("#txtEstadoIDR").val(),
        XID_PELIGRO_RBS: $("#txtPeligro").val()
    };

    $.ajax({
        dataType: "json",
        url: "/DashboardRBS/AjaxGrafico",
        data: objData,
        beforeSend: function () {
            bloquoteObject();
        },
        success: function (data) {
            console.log(data);
            var dataResultadoEstado = data.ResultadoEstado;
            var dataResultadoPeligro = data.ResultadoPeligro;
            var dataResultadoTipoPeligro = data.ResultadoTipoPeligro;

            var seriesData = [];
            var categorias = [];

            dataResultadoEstado.forEach(function (certificado) {
                categorias.push(certificado.NRO_CERTIFICADO);
                                
                certificado.Series.forEach(function (serie) {
                    seriesData.push({
                        name: serie.DESCRIPCION,
                        data: [serie.TOTAL],
                        color: serie.COLOR
                    });
                });
            });



            $("#chartEstado").kendoChart({
                
                legend: {
                    position: "bottom",
                    visible: true,
                    labels: {
                        font: "11px Calibri"
                    }
                },
                seriesDefaults: {
                    type: "column",
                    stack: true
                },
                series: seriesData,
                categoryAxis: {
                    categories: categorias,
                    lmajorGridLines: {
                        visible: false
                    },
                    labels: {
                        font: "10px Calibri"
                    }
                },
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
                tooltip: {
                    visible: true,
                    format: "{0}",
                    template: '<div style="color: black;">#= series.name #: #= value #</div>'
                }
            });


            var seriesData = [];
            var categorias = [];

            // Primero obtenemos las categorías (todos los CODIGOS únicos)
            dataResultadoPeligro.forEach(function (certificado) {
                certificado.Datos.forEach(function (dato) {
                    if (!categorias.includes(dato.CODIGO)) {
                        categorias.push(dato.CODIGO);
                    }
                });
            });

            // Luego, construimos las series de datos por NRO_CERTIFICADO
            dataResultadoPeligro.forEach(function (certificado) {
                var dataSerie = categorias.map(function (codigo) {
                    var entry = certificado.Datos.find(function (dato) {
                        return dato.CODIGO === codigo;
                    });
                    return entry ? entry.TOTAL : 0;  // Si no hay datos para ese CODIGO, usar 0
                });

                seriesData.push({
                    name: certificado.NRO_CERTIFICADO, // NRO_CERTIFICADO como nombre de la serie
                    data: dataSerie,                   // Totales por CODIGO
                    stack: true                        // Hacer que las barras sean apiladas
                });
            });

            $("#chartPeligro").kendoChart({
                legend: {
                    position: "bottom",
                    visible: true,
                    labels: {
                        font: "11px Calibri"
                    }
                },
                seriesDefaults: {
                    type: "column",
                    stack: true
                },
                series: seriesData, // Series de datos
                categoryAxis: {
                    categories: categorias,
                    lmajorGridLines: {
                        visible: false
                    },
                    labels: {
                        font: "10px Calibri",
                        rotation: 90
                    }
                },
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
                tooltip: {
                    visible: true,
                    format: "{0}",
                    template: "#= series.name #: #= value #"
                }
            });

            

            var seriesData = [];
            var categorias = [];

            dataResultadoTipoPeligro.forEach(function (certificado) {
                categorias.push(certificado.NRO_CERTIFICADO);

                certificado.Series.forEach(function (serie) {
                    seriesData.push({
                        name: serie.ABREVIATURA,
                        data: [serie.TOTAL]/*,
                        color: serie.COLOR*/
                    });
                });
            });

            $("#chartTipoPeligro").kendoChart({

                legend: {
                    position: "bottom",
                    visible: true,
                    labels: {
                        font: "11px Calibri"
                    }
                },
                seriesDefaults: {
                    type: "column",
                    stack: true
                },
                series: seriesData,
                categoryAxis: {
                    categories: categorias,
                    lmajorGridLines: {
                        visible: false
                    },
                    labels: {
                        font: "10px Calibri"
                    }
                },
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
                tooltip: {
                    visible: true,
                    format: "{0}",
                    template: '<div style="color: black;">#= series.name #: #= value #</div>'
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