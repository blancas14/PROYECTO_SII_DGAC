$(document).ready(function () {
    
    $("#ID_ANO").css("width", "100%").kendoComboBox({
            placeholder: "[SELECCIONE]",
            dataTextField: "text",
            dataValueField: "value",
            filter: "contains",
            change: function () {
                var cmb = this;
                console.log(cmb);
                // selectedIndex of -1 indicates custom value
                if (cmb.selectedIndex < 0) {
                    cmb.value('');
                }
                else {
                    $("#divError").hide();
                    cargargrid();
                }
            }
        });

    $("#ID_ANO").data("kendoComboBox").enable(false);


        cargargrid();

        $("#btnBuscar").click(function () {
            $("#divError").hide();
            cargargrid();

        });

        $("#grid").on("click", ".k-grid-Generar", function (e) {
            e.preventDefault();


            var grid = $("#grid").data("kendoGrid");
            var dataItem = grid.dataItem($(this).closest("tr"));

            console.log(dataItem.FLG_SITUACION);

            if (dataItem.FLG_SITUACION == "true")
            {
                bootbox.alert("<b>El registro seleccionado ya ha sido replicado</b>");
            }else{

                bootbox.confirm("<b>¿Desea replicar los registros de los proveedores de servicios aeronáuticos con sus respectivos inspectores del plan anual anterior al nuevo plan anual " + dataItem.DESC_ANO + "?. Una vez ejecutado no se podrá revertir el proceso</b>", function (res) {
                    if (res) {
                        $("#divError").hide();
                        var T_GENM_REPLICA_VIGILANCIA = {
                            ID_ANO: dataItem.ID_ANO,
                            DESC_ANO: dataItem.DESC_ANO,
                            ID_COORDINACION_TECNICA: dataItem.ID_COORDINACION_TECNICA
                        }

                        $.ajax({
                            datatype: 'json',
                            contentType: "application/json",
                            url: '/ReplicaVigilancia/SaveReplicaAeronavegabilidad',
                            type: 'POST',
                            data: JSON.stringify({ oReplica: T_GENM_REPLICA_VIGILANCIA }),
                            beforeSend: function () {
                                bloquoteObject();
                            },
                            success: function (data) {

                                if (!data.rpta) {
                                    errorAddModelo("divError", "ulListaError", data.errores);
                                } else {
                                    window.location = "/ReplicaVigilancia/IndexAeronavegabilidad";
                                }

                                desbloqObject();

                            }
                        }).fail(function (jqxhr, textStatus, error) {
                            var err = textStatus + ', ' + error;
                            console.log("Request Failed: " + err);
                            desbloqObject();
                        });

                    }
                });

            }

            

        });


});


function cargargrid() {

    $("#grid").html('');


    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                type: "POST",
                url: "/ReplicaVigilancia/ListarAeronavegabilidad",
                contentType: "application/json",
                dataType: 'json'
            },
            parameterMap: function (options, operation) {
                //string txtMatricula, string txtSerie, string XESTADO, int page = 0, int pageSize = 10
                return JSON.stringify({ objAnio: $('#ID_ANO').val(), page: options.page, pageSize: options.pageSize });
            }
        },
        schema: {
            data: "l_GENM_REPLICA_VIGILANCIA",
            total: "pageSize",
            type: 'json',
            model: {
                fields: {
                    XID_REPLICA_VIGILANCIA: { type: "string" },
                    DESC_ANO: { type: "string" },
                    DESC_CT: { type: "string" },
                    FLG_SITUACION: { type: "bool" },
                    ID_ANO: { type: "string" },
                    ID_COORDINACION_TECNICA: { type: "string" }
                }
            }
        },
        pageSize: 10,
        serverPaging: true,
        serverFiltering: true,
        serverSorting: true
    });

    var grid = $("#grid").kendoGrid({

        dataSource: dataSource,
        scrollable: true,
        pageable: true,
        selectable: "multiple",
        //height: 400,
        columns: [
            {
                field: "XID_REPLICA_VIGILANCIA",
                title: "XID_REPLICA_VIGILANCIA",
                hidden: true
            }, {
                field: "DESC_ANO",
                title: "AÑO",
                width: 120
            }, {
                field: "DESC_CT",
                flex: 1,
                title: "COORDINACIÓN TÉCNICA"
            }, {
                field: "FLG_SITUACION",
                width: 190,
                title: "SITUACIÓN",
                template: "# if (!FLG_SITUACION) {# <span class='badge badge-danger'>Por replicar</span> # } else {# <span class='badge badge-success'>Replicado</span> #} #"
            }, {
                title: "<div align=center>ACCIONES</div>",
                template: " <div align=center> " +
                            "<a class='btn btn-success btn-xs k-grid-Generar' data-toggle='tooltip' data-placement='bottom' title='Generar Replica'><span class='glyphicon glyphicon-ok'></span></a>" +
                            //"<a class='btn btn-danger btn-xs k-grid-EliminarNO' data-toggle='tooltip' data-placement='bottom' title='Eliminar Suceso'><span class='glyphicon glyphicon-trash'></span></a>" +
                            "</div>",
                width: 200
            }]
    }).data("kendoGrid");

}

