$(document).ready(function () {
    $(window).load(function () {

        $("#l_Ano").css("width", "100%").kendoComboBox({
            placeholder: "[SELECCIONE]",
            dataTextField: "text",
            dataValueField: "value",
            filter: "contains",
            change: function (e) {

                var cmb = this;
                if (cmb.selectedIndex < 0) {
                    cmb.value('');
                }
                else {
                    CargaParteMencualAeronave();
                    //CargaParteMensualMotor();
                }
            }
        });

        CargaParteMencualAeronave();
        //CargaParteMensualMotor();
    });

});


function CargaParteMencualAeronave() {

    var _xid_aeronave_pa = $("#XID_AERONAVE_PA").val();
    var anio = $("#l_Ano").data("kendoComboBox").value();
    
    $.ajax({
        datatype: 'json',
        contentType: "application/json",
        url: '/ConsultaInfoAeronave/_GetChart_BasicLine',
        type: 'POST',
        data: JSON.stringify({
            XID_AERONAVE_PA: _xid_aeronave_pa,
            XID_ANIO : anio
        }),
        beforeSend: function () {
            bloquoteObject();
        },
        success: function (data) {

            console.log(data.o_BasicLine);
            console.log(data.o_BasicLine.title);
            console.log(data.o_BasicLine.subtitle);
            console.log(data.o_BasicLine.xAxis);
            console.log(data.o_BasicLine.yAxis);
            console.log(data.o_BasicLine.series);

            //Charts_BasicLine("container1", data.o_BasicLine);

            desbloqObject();

        }
    }).fail(function (jqxhr, textStatus, error) {
        var err = textStatus + ', ' + error;
        console.log("Request Failed: " + err);
        desbloqObject();
    });

    /*
    var title = {
        text: 'Average Temperatures of Cities'
    };
    var subtitle = {
        text: 'Source: worldClimate.com'
    };
    var xAxis = {
        categories: ['Jan', 'Feb', 'Mar', 'Apr', 'May', 'Jun',
           'Jul', 'Aug', 'Sep', 'Oct', 'Nov', 'Dec']
    };
    var yAxis = {
        title: {
            text: 'Temperature (\xB0C)'
        },
        plotLines: [{
            value: 0,
            width: 1,
            color: '#808080'
        }]
    };
    var tooltip = {
        valueSuffix: '\xB0C'
    }
    var legend = {
        layout: 'vertical',
        align: 'right',
        verticalAlign: 'middle',
        borderWidth: 0
    };
    var series = [{
        name: 'Tokyo',
        data: [7.0, 6.9, 9.5, 14.5, 18.2, 21.5, 25.2,
           26.5, 23.3, 18.3, 13.9, 9.6]
    },
       {
           name: 'New York',
           data: [-0.2, 0.8, 5.7, 11.3, 17.0, 22.0, 24.8,
              24.1, 20.1, 14.1, 8.6, 2.5]
       },
       {
           name: 'London',
           data: [3.9, 4.2, 5.7, 8.5, 11.9, 15.2, 17.0,
              16.6, 14.2, 10.3, 6.6, 4.8]
       }
    ];

    console.log(title);
    */


    //var ObjectCharts = 


    //Charts_BasicLine("container1", ObjectCharts);

    /*
    $("#container1").html('');

    Highcharts.chart('container1', {
        title: {
            text: 'Horas de Aeronave'
        },
        yAxis: {
            title: {
                text: 'Horas de vuelo'
            }
        },
        xAxis: {
            categories: ['Ene', 'Feb', 'Mar', 'Abr', 'May', 'Jun',
               'Jul', 'Ago', 'Sep', 'Oct', 'Nov', 'Dic'],
            title: {
                text: 'Parte Mensual'
            }
        },
        plotOptions: {
            series: {
                cursor: 'pointer',
                point: {
                    events: {
                        click: function (e) {
                            _ClickPoint

                            //alert('Category: ' + this.category + ', value: ' + this.y);
                        }
                    }
                }
            }
        },
        series: [{
            name: 'Aeronave',
            data: [43934, 52503, 57177, 69658, 97031, 119931, 137133, 154175, 97031, 119931, 137133, 154175]
        }
        ],
        responsive: {
            rules: [{
                condition: {
                    maxWidth: 500
                }
            }]
        }

    });
    */

}

function CargaParteMensualMotor() {

    $("#container2").html('');

    Highcharts.chart('container2', {

        title: {
            text: 'Horas de Motor'
        },
        yAxis: {
            title: {
                text: 'Horas de vuelo'
            }
        },
        xAxis: {
            categories: ['Ene', 'Feb', 'Mar', 'Abr', 'May', 'Jun',
               'Jul', 'Ago', 'Sep', 'Oct', 'Nov', 'Dic'],
            title: {
                text: 'Parte Mensual'
            }
        },
        plotOptions: {
            series: {
                cursor: 'pointer',
                point: {
                    events: {
                        click: function () {
                            alert('Category: ' + this.category + ', value: ' + this.y);
                        }
                    }
                }
            }
        },
        series: [
        {
            name: 'Posicion 1',
            data: [24916, 24064, 29742, 29851, 32490, 30282, 38121, 40434, 32490, 30282, 38121, 40434]
        }, {
            name: 'Posicion 2',
            data: [11744, 17722, 16005, 19771, 20185, 24377, 32147, 39387, 20185, 24377, 32147, 39387]
        }

        ],

        responsive: {
            rules: [{
                condition: {
                    maxWidth: 500
                }
            }]
        }

    });
}



/*
$(document).ready(function() {
            var title = {
               text: 'Average Temperatures of Cities'   
            };
            var subtitle = {
               text: 'Source: worldClimate.com'
            };
            var xAxis = {
               categories: ['Jan', 'Feb', 'Mar', 'Apr', 'May', 'Jun',
                  'Jul', 'Aug', 'Sep', 'Oct', 'Nov', 'Dec']
            };
            var yAxis = {
               title: {
                  text: 'Temperature (\xB0C)'
               },
               plotLines: [{
                  value: 0,
                  width: 1,
                  color: '#808080'
               }]
            };   
            var tooltip = {
               valueSuffix: '\xB0C'
            }
            var legend = {
               layout: 'vertical',
               align: 'right',
               verticalAlign: 'middle',
               borderWidth: 0
            };
            var series =  [{
                  name: 'Tokyo',
                  data: [7.0, 6.9, 9.5, 14.5, 18.2, 21.5, 25.2,
                     26.5, 23.3, 18.3, 13.9, 9.6]
               }, 
               {
                  name: 'New York',
                  data: [-0.2, 0.8, 5.7, 11.3, 17.0, 22.0, 24.8,
                     24.1, 20.1, 14.1, 8.6, 2.5]
               }, 
               {
                  name: 'London',
                  data: [3.9, 4.2, 5.7, 8.5, 11.9, 15.2, 17.0, 
                     16.6, 14.2, 10.3, 6.6, 4.8]
               }
            ];

            var json = {};
            json.title = title;
            json.subtitle = subtitle;
            json.xAxis = xAxis;
            json.yAxis = yAxis;
            json.tooltip = tooltip;
            json.legend = legend;
            json.series = series;
            
            $('#container').highcharts(json);
         });

*/
