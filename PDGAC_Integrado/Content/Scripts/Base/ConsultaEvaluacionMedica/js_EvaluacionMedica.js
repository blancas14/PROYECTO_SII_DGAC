$(document).ready(function () {
    
    cargarEvaluacionMedica();

    $("#btnRechazarEvaluaciones").click(function () {

        var dataEvaluacionMedica = $("#gridEvaluacionMedica").data("kendoGrid");
        var itemDataEvaluacionMedica = dataEvaluacionMedica.dataItem(dataEvaluacionMedica.select());

        
        if (itemDataEvaluacionMedica != undefined) {

            var url = $(this).attr('data-url');
            var seccionModal = ".seccionModal2";
            var seccionContenedor = ".contenedor2";

            
            $.ajax({
                url: url + '?XEVAL_EXAM=' + itemDataEvaluacionMedica.XID_RES_EVAL_EXAMEN,
                beforeSend: function () {
                    bloquoteModal();
                },
                success: function (data) {
                    desbloqModal();
                    $(seccionModal).html(data);
                    $(seccionContenedor).modal('show');
                },
                error: function (xhr, ajaxOptions, thrownError) {
                    console.log(xhr.status);
                    console.log(xhr.responseText);
                    console.log(thrownError);
                }
            });

        }
        else {
            bootbox.alert("Seleccione un registro de la tabla");
        }
        
    });
});


function cargarEvaluacionMedica() {

    $("#gridEvaluacionMedica").html('');


    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                type: "POST",
                url: "/ConsultaEvaluacionMedica/ListarEvaluacionMedica",
                contentType: "application/json",
                dataType: 'json'
            },
            parameterMap: function (options, operation) {
                return JSON.stringify({ objPaciente: $('#XID_PACIENTE').val(), page: options.page, pageSize: options.pageSize });
            }
        },
        schema: {
            data: "l_GENM_EVALUACION_MEDICA",
            total: "pageSize",
            type: 'json',
            model: {
                fields: {
                    XID_RES_EVAL_EXAMEN: { type: "string" },
                    XID_NRO_EVAL_FICHA: { type: "string" },
                    XDES_TIP_LICENCIA: { type: "string" },
                    XDES_TIP_MOT_EVA_LIC: { type: "string" },
                    XDES_TIP_CLASE: { type: "string" },
                    XFECHA_EVALUACION: { type: "string" },
                    XDES_RESUL_EVAL: { type: "string" },
                    XFECHA_CARGA: { type: "string" },
                    XHORA_CARGA: { type: "string" }
                }
            }
        },
        pageSize: 3,
        serverPaging: true,
        serverFiltering: true,
        serverSorting: true
    });

    var grid = $("#gridEvaluacionMedica").kendoGrid({

        dataSource: dataSource,
        scrollable: true,
        pageable: true,
        selectable: true,
        change: onChangeSinAsociar,
        columns: [
            {
                field: "XID_RES_EVAL_EXAMEN",
                title: "ID_RES_EVAL_EXAMEN",
                hidden: true
            },{
                field: "XID_NRO_EVAL_FICHA",
                title: "ID_NRO_EVAL_FICHA",
                hidden: true
            }, {
                field: "XDES_TIP_LICENCIA",
                title: "TIPO LICENCIA",
                flex: 1
            }, {
                field: "XDES_TIP_MOT_EVA_LIC",
                title: "TIPO EVALUACIÓN",
                flex: 1
            }, {
                field: "XDES_TIP_CLASE",
                title: "CLASE",
                flex: 1
            }, {
                field: "XFECHA_EVALUACION",
                title: "FECHA EVALUACION",
                flex: 1
            }, {
                field: "XDES_RESUL_EVAL",
                title: "RESULTADO",
                flex: 1
            }, {
                field: "XFECHA_CARGA",
                title: "FECHA CARGA",
                flex: 1
            }, {
                field: "XHORA_CARGA",
                title: "HORA CARGA",
                flex: 1
            }]
    }).data("kendoGrid");

}

function onChangeSinAsociar(arg) {
    var entityGrid = $("#gridEvaluacionMedica").data("kendoGrid");
    var selectedItem = entityGrid.dataItem(entityGrid.select());

    $.ajax({
        datatype: 'json',
        url: '/EvaluacionMedica/VerEvaluacionMedicaRpt',
        type: 'POST',
        contentType: "application/json",
        data: JSON.stringify({
            XID_NRO_EVAL_FICHA: selectedItem.XID_NRO_EVAL_FICHA,
            XOPCIONEVALMED: $("#txtSinAsociar").val()
        }),
        beforeSend: function () {
            bloquoteObject();
        },
        success: function (data) {
            console.log(data);

            if (!data.rpta) {
                //errorAddModelo("divError", "ulListaError", data.errores);
                //console.log(":D");
            } else {
                //console.log("XD");
                //$("#reporteSinAsociar").html('<object data="data:application/pdf;base64,' + data.beReporte + '" style=" width: 100%; min-height: 500px;" type="application/pdf"></object>');                
                //$("#reporteSinAsociar").html(data.beReporte);
                ViewReport("reporteSinAsociar", data.beReporte);
            }

            desbloqObject();
        }
    }).fail(function (jqxhr, textStatus, error) {
        var err = textStatus + ', ' + error;
        desbloqObject();
    });
}