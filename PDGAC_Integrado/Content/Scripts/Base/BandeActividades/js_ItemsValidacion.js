$(document).ready(function () {
    $(window).load(function () {
        CargarAreas();
        CargaGridItemsEvaluacion();

    });

    $('[data-toggle="tooltip"]').tooltip();

    $("#btnRemoveItem").click(function () {

        
        var dataDetalleInfractor = $("#divGridItems").data("kendoGrid");
        var itemDataInfractor = dataDetalleInfractor.dataItem(dataDetalleInfractor.select());
        if (itemDataInfractor != undefined) {
            $("#divGridItems")
                        .data("kendoGrid")
                        .dataSource
                        .remove(itemDataInfractor);
    
            var Count_Row = $("#divGridItems").data("kendoGrid").dataSource.data().length
            var msms = Count_Row + ' Items';
    
            $("#lblCantItems").html(msms);
    
        }
        else {
            bootbox.alert("Debe Seleccionar un Item");
        }
        
    });

    $("#btnSaveEvaluacion").click(function () {

        if (ValidaSaveEvaluacion()) {
            var l_Items = [];
            var gridItems = $("#divGridItems").data("kendoGrid").dataSource.data();

            $.each(gridItems, function (index, item) {
                var T_GEND_HDESIGNACION_RESPUESTA = {
                    XID_ITEM_GIRO_AREA: item.XID_ITEM_GIRO_AREA,
                    XID_TIPO_DOC_TRAMITE: item.XID_TIPO_DOC_TRAMITE,
                    NUM_DOC_TRAMITE: item.NUM_DOC_TRAMITE,
                    XID_ANO: item.XID_ANO,
                    STR_FEC_OFICIO: item.STR_FEC_OFICIO,
                    RESUMEN_RESPUESTA: item.RESUMEN_RESPUESTA,
                    FLG_PRESENTO: item.FLG_PRESENTO
                }

                l_Items.push(T_GEND_HDESIGNACION_RESPUESTA);
            })

            console.log(l_Items);
            //console.log($("#XID_DESIGNACION_REUNION").val());


            $.ajax({
                datatype: 'json',
                contentType: "application/json",
                url: '/BandeActividades/SaveItemsEvaluacion',
                type: 'POST',
                data: JSON.stringify({
                    lobj_respuesta: l_Items,
                    xid_designacion_reunion: $("#XID_DESIGNACION_REUNION").val()
                }),
                beforeSend: function () {
                    bloquoteObject();
                },
                success: function (data) {
                    console.log(data);
                    if (!data.rpta) {
                        errorAddModelo("divErrorRegistro", "ulListarrorRegistro", data.errores);
                    } else {

                        bootbox.alert('Se ejecuto correctamente');
                        $(location).attr("href", "Index");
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


});

function ValidaSaveEvaluacion() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    var Count_Row = $("#divGridItems").data("kendoGrid").dataSource.data().length;

    if (Count_Row == 0) {
        flg = false;
        $('#divGridItems').parents("span").addClass("valError");
        objData.push({ "divGridItems": [{ ErrorMessage: "Debe agregar almenos un item en su evaluación" }] })
    }

    if (flg) {
        $("#divErrorRegistro").hide();
    }
    else {
        $("#divErrorRegistro").html('<strong>No se puede grabar</strong><ul id="ulListarrorRegistro"></ul>');
        errorAddJS("divErrorRegistro", "ulListarrorRegistro", objData)
    }

    return flg;
}

function CargarAreas()
{
    $.ajax({
        datatype: 'json',
        url: '/BandeActividades/MostrarAreas',
        type: 'POST',
        contentType: "application/json",
        data: JSON.stringify({
            Id_Id_ProcesoCertificacion: $("#XID_PROCESO_CERTIFICACION").val()
        }),
        beforeSend: function () {
            bloquoteObject();
        },
        success: function (data) {
            console.log(data);
            $("#div_Evaluacion").html(data.resultado);
            MuestraItems();
            desbloqObject();
        }

    }).fail(function (jqxhr, textStatus, error) {
        var err = textStatus + ', ' + error;
        desbloqObject();
    });
}

function MuestraItems()
{
    var objData = [];
    $('.tree_view').each(function (index, value) {
        objData.push({id:$(this).attr('id')
                     , data_tree: $(this).attr('data_tree')
        });
    });

    if (objData.length>0)
    {
        $.each(objData, function (index, value) {
            CargarTreeView(value);
        });
    }
    
}

function CargarTreeView(object) {
    
    var xid_GiroAreaEval = Object.values(object)[1];
    var id_tree = Object.values(object)[0];

    console.log(xid_GiroAreaEval+' - '+id_tree);

  
    var datasource = new kendo.data.HierarchicalDataSource({
        transport: {
            read: {
                url: "/GiroAreaEvaluacion/ListarTree?xid_GiroAreaEval=" +xid_GiroAreaEval ,
                dataType: 'json',
                cache: false
            }
        },
        schema: {
            model: {
                id: 'id',
                hasChildren: 'hasChildren',
                children: 'items',
                fields: {
                    text: 'text'
                }
            }
        }
    });

    var treeview = $("#" + id_tree).kendoTreeView({
        dataSource: datasource,
        //dragAndDrop: true,
        //drop: onDrop,
        //dataBound: ondata,
        select: function (e) {
            
            var id = $("#" + id_tree).getKendoTreeView().dataItem(e.node).id;

            ShowModal(id);

            //$("#XID_ITEM_GIRO_AREA").val(id);
            //$("#btnEditarOpcionMenu").attr("data-url", "/GiroAreaEvaluacion/ItemGiroArea?Index=" + id);
            
        },
        messages: {
            loading: "Cargando..."
        }
    });
}

function ShowModal(value) {
    /*
    bootbox.confirm("¿Esta seguro de Realizar una evaluacion?", function (result) {
        if (result) {
        */
            //var url = $(this).attr('data-url') + '?Index=' + itemDataColorOjo.XID_COLOR_OJO;
            var url = "DatosEvaluacion?xid_item=" + value + "&xid_designacion_reunion=" + $("#XID_DESIGNACION_REUNION").val() + "&xid_proceso_certificacion=" + $("#XID_PROCESO_CERTIFICACION").val();
            var divModal = $(this).attr('data-div');
            var divContenedor = $(this).attr('data-contenedor');

            var seccionModal = ".seccionModal";
            var seccionContenedor = ".contenedor";

            if (divModal) {
                seccionModal = "#" + divModal;
            }

            if (divContenedor) {
                seccionContenedor = "#" + divContenedor;
            }

            $.ajax({
                url: url,
                beforeSend: function () {
                    bloquoteObject();
                },
                success: function (data) {
                    desbloqObject();
                    $(seccionModal).html(data);
                    $(seccionContenedor).modal('show');
                }
            });
            /*
        }
    });
    */
    
}


function RemoveSelected(id_tree) {

    var treeview = $("#" + id_tree).data("kendoTreeView");
    treeview.select() //gets currently selected <li> element
        .find("span.k-state-selected")
            .removeClass("k-state-selected"); //removes the highlight class
    

}

function CargaGridItemsEvaluacion(){
    $("#divGridItems").html('');

    
    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                type: "POST",
                url: "/BandeActividades/ListarItemsEvaluacion",
                contentType: "application/json",
                dataType: 'json'
            },
            parameterMap: function (options, operation) {
                return JSON.stringify({ xid_designacion_reunion: $('#XID_DESIGNACION_REUNION').val() });
            }
        },
        schema: {
            data: "l_GEND_HDESIGNACION_RESPUESTA",
            total: "pageSize",
            type: 'json',
            model: {
                fields: {
                    XID_AREA_EVALUACION: { type: "string" },
                    DESC_AREA_EVALUACION: { type: "string" },
                    XID_ITEM_GIRO_AREA: { type: "string" },
                    DESC_ITEM_EVALUACION: { type: "string" },
                    XID_TIPO_DOC_TRAMITE: { type: "string" },
                    NUM_DOC_TRAMITE: { type: "string" },
                    XID_ANO: { type: "string" },
                    STR_NUM_DOC_TRAMITE: { type: "string" },
                    STR_FEC_OFICIO: { type: "string" },
                    RESUMEN_RESPUESTA: { type: "string" },
                    FLG_PRESENTO: { type: "string" },
                    XFLG_PRESENTO: { type: "string" }

                }
            }
        },
        //pageSize: 10,
        serverPaging: true,
        serverFiltering: true,
        serverSorting: true
    });


    var grid = $("#divGridItems").kendoGrid({

        dataSource: dataSource,
        scrollable: true,
        pageable: false,
        selectable: "simple",
        //height: 400,
        columns: [
             {
                 field: "XID_AREA_EVALUACION",
                 title: "XID_AREA_EVALUACION",
                 hidden:true
             }, {
                 field: "DESC_AREA_EVALUACION",
                 title: "<div style='text-align:center;'><strong>AREA</strong></div>",
                 width: 70
             }, {
                 field: "XID_ITEM_GIRO_AREA",
                 title: "XID_ITEM_GIRO_AREA",
                 hidden: true
             }, {
                 field: "DESC_ITEM_EVALUACION",
                 title: "<div style='text-align:center;'><strong>ITEM</strong></div>",
                 width: 150
             }, {
                 field: "XID_TIPO_DOC_TRAMITE",
                 title: "XID_TIPO_DOC_TRAMITE",
                 hidden: true
             }, {
                 field: "NUM_DOC_TRAMITE",
                 title: "NUM_DOC_TRAMITE",
                 hidden: true
             }, {
                 field: "XID_ANO",
                 title: "XID_ANO",
                 hidden: true
             }, {
                 field: "STR_NUM_DOC_TRAMITE",
                 title: "<div style='text-align:center;'><strong>DOCUMENTO</strong></div>",
                 width: 70
             }, {
                 field: "STR_FEC_OFICIO",
                 title: "<div style='text-align:center;'><strong>FECHA</strong></div>",
                 width: 50
             }, {
                 field: "RESUMEN_RESPUESTA",
                 title: "<div style='text-align:center;'><strong>RESPUESTA</strong></div>",
                 width: 150
             }, {
                 field: "FLG_PRESENTO",
                 title: "FLG_PRESENTO",
                 hidden: true
             }, {
                 field: "XFLG_PRESENTO",
                 title: "<div style='text-align:center;'><strong>ESTADO</strong></div>",
                 width: 50
             }]
    }).data("kendoGrid");


}






