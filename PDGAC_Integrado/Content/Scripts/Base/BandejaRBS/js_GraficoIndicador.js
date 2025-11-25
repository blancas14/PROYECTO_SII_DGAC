$(function () {

    inicializarGrafico();
    $('.nav-tabs a').click(function (e) {
        e.preventDefault();
        
        var dataId = $(this).data('id');
        verGrafico(dataId);
    });

    
    $("#btnBack").bind("click", function () {
        url = "/BandejaRBS/Index";
        window.location = url;
    });

});

function inicializarGrafico() {
    var activeTab = $('.nav-tabs li.active a');
    var dataId = activeTab.data('id');
    if (dataId) {
        verGrafico(dataId);
    }
}


function verGrafico(dataId) {
    
    $.ajax({
        type: 'GET',
        url: '/BandejaRBS/Grafico',
        data: {
            Index: $("#XID_VIGILANCIA_RBS").val(),
            Id_Indicador: dataId
        },
        datatype: "json",
        beforeSend: function () {
            bloquoteObject();
        },
        success: function (data) {
            console.log(data);

            var dataPreceding = data.ResultP;
            var dataCurrent = data.ResultA;
            var dataValorMeta = data.ValorMeta;
            var dataValorPromedio = data.ValorPromedio;

            $("#chartP").kendoChart({
                dataSource: {
                    data: dataPreceding
                },
                legend: {
                    position: "top",
                    visible: true,
                    labels: {
                        font: "bold 10px Arial Narrow"
                    },
                },
                seriesDefaults: {
                    type: "line",
                    labels: {
                        visible: true,
                        background: "transparent",
                        font: "bold 10px Arial Narrow"
                    }
                },
                series: [{
                    field: "INCIDENTE_RATE",
                    name: "Año Precedente",
                    color: "#0070C0" 
                },
                {
                    name: "Ave",
                    data: dataPreceding.map(function (item) {
                        return { text: item.DESC_MES, value: item.PROMEDIO };
                    }),
                    type: "line",
                    dashType: "solid",
                    color: "#000000",
                    width: 2,
                    markers: {
                        visible: false
                    },
                    labels: {
                        visible: false
                    },
                    tooltip: {
                        visible: true,
                        template: '<div style="color: white;">Ave: #= value #</div>'
                    }
                }
                ],
                valueAxis: {
                    labels: {
                        font: "bold 10px Arial Narrow"
                    },
                    line: {
                        visible: true,
                    },
                    majorGridLines: {
                        visible: false
                    },
                    minorGridLines: {
                        visible: false
                    }
                },
                categoryAxis: {
                    field: "DESC_MES",
                    majorGridLines: {
                        visible: false
                    },
                    labels: {
                        font: "bold 10px Arial Narrow"
                    }
                }
            });


            $("#chart").kendoChart({
                dataSource: {
                    data: dataCurrent
                },
                legend: {
                    position: "top",
                    visible: true,
                    labels: {
                        font: "bold 10px Arial Narrow"
                    },
                },
                seriesDefaults: {
                    type: "line",
                    labels: {
                        visible: true,
                        background: "transparent",
                        font: "bold 10px Arial Narrow"
                    }
                },
                series: [{
                        field: "INCIDENTE_RATE",
                        name: "Año Actual"
                    },
                    {
                        name: "Ave+1SD",
                        data: dataCurrent.map(function (item) {
                            return { text: item.DESC_MES, value: item.AVE_1SD };
                        }),
                        type: "line",
                        dashType: "solid", 
                        color: "#9DC3E6",
                        width: 2,
                        markers: {
                            visible: false 
                        },
                        labels: {
                            visible: false 
                        },
                        tooltip: {
                            visible: true,
                            template: '<div style="color: white;">Ave+1SD: #= value #</div>'
                        }
                    },                
                    {
                        name: "Ave+2SD",
                        data: dataCurrent.map(function (item) {
                            return { text: item.DESC_MES, value: item.AVE_2SD };
                        }),
                        type: "line",
                        dashType: "solid",
                        color: "#1F4E78",
                        width: 2,
                        markers: {
                            visible: false
                        },
                        labels: {
                            visible: false
                        },
                        tooltip: {
                            visible: true,
                            template: '<div style="color: white;">Ave+2SD: #= value #</div>'
                        }
                    },
                    {
                        name: "Ave+3 SD",
                        data: dataCurrent.map(function (item) {
                            return { text: item.DESC_MES, value: item.AVE_3SD };
                        }),
                        type: "line",
                        dashType: "solid", 
                        color: "#0070C0",
                        width: 2,
                        markers: {
                            visible: false 
                        },
                        labels: {
                            visible: false 
                        },
                        tooltip: {
                            visible: true,
                            template: '<div style="color: white;">Ave+3SD: #= value #</div>'
                        }
                    },
                    {                        
                        name: "Target",
                        data: dataCurrent.map(function (item) {
                            return { text: item.DESC_MES, value: item.TARGET_LINE };
                        }),
                        type: "line",
                        dashType: "dot",
                        color: "#00B050",
                        width: 2,
                        markers: {
                            visible: false
                        },
                        labels: {
                            visible: false
                        },
                        tooltip: {
                            visible: true,
                            template: '<div style="color: white;">Target: #= value #</div>'
                        }
                    }
                ],
                valueAxis: {
                    labels: {
                        font: "bold 10px Arial Narrow"
                    },
                    line: {
                        visible: true
                    },
                    majorGridLines: {
                        visible: false
                    },
                    minorGridLines: {
                        visible: false
                    }
                },
                categoryAxis: {
                    field: "DESC_MES",
                    majorGridLines: {
                        visible: false
                    },
                    labels: {
                        font: "bold 10px Arial Narrow"
                    }
                }
            });

            $("#valorMeta").html(dataValorMeta);
            $("#valorPromedio").html(dataValorPromedio);

            desbloqObject();
        },
        error: function (request, status, error) {
            alert('error');
            desbloqObject();
        }
    });
}