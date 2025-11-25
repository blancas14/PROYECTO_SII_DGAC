$(document).ready(function () {

    CargarConsultaInspeccion();

    $("#btnRegistrarAsociarOficioa").click(function () {

        var url = $(this).attr('data-url');
        var seccionModal = ".seccionModal3";
        var seccionContenedor = ".contenedor3";

        console.log(url + '?XINPECCION=' + $("#XINSPECCION").val());

        $.ajax({
            url: url + '?XINPECCION=' + $("#XINSPECCION").val(),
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
    });

    $("#btnRegistrarAsociarOficio").click(function () {
        
        
        var inspecciones = $("#XINSPECCION").val();
        var grid = $("#gridListarInspeccionAvsec").data("kendoGrid");
        var selectedRowsListAvsec = $(".k-state-selected", "#gridListarInspeccionAvsec");


        if (!selectedRowsListAvsec.length > 0) {
            bootbox.alert("Seleccione al menos una discrepancia!!!");
        }
        else {
            //desbloqModal();
            //$("#contenedor2").modal('hide');
                //Cerrar();
            
                var ListInspAvsec = [];
                
                $.each(checkedIdsListAvsec, function (index, item) {
                                        
                    ListInspAvsec.push(item.XINSPECCION);
                });
                console.log(ListInspAvsec.join());
                
                
                

                var url = "/OficioInspeccion/Oficio";

                var seccionModal = ".seccionModal3";
                var seccionContenedor = ".contenedor3";
                var divModal = "";
                var divContenedor = "";

                seccionModal = ($.trim(divModal).length > 0) ? "#" + divModal : seccionModal;
                seccionContenedor = ($.trim(divContenedor).length > 0) ? "#" + divContenedor : seccionContenedor;
                
                $.ajax({
                    datatype: 'json',
                    contentType: "application/json",
                    url: url,
                    type: 'POST',
                    data: JSON.stringify({ XINPECCION: inspecciones, objInspAvsec: ListInspAvsec.join() }),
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

    });
    
});

var checkedIdsListAvsec = {};

//on click of the checkbox:
function selectRowAvsecListID() {
    var checked = this.checked,
    row = $(this).closest("tr"),
    grid = $("#gridListarInspeccionAvsec").data("kendoGrid"),
    dataItem = grid.dataItem(row);


    if (checked) {
        //-select the row
        row.addClass("k-state-selected");
        checkedIdsListAvsec[dataItem.id] = { "ID_INSPECCION": dataItem.ID_INSPECCION, "XINSPECCION": dataItem.XINSPECCION };
        console.log(checkedIdsListAvsec);
    } else {
        //-remove selection
        delete checkedIdsListAvsec[dataItem.id];
        row.removeClass("k-state-selected");
        console.log(checkedIdsListAvsec);
    }
}


function CargarConsultaInspeccion() {
    $("#gridListarInspeccionAvsec").html('');


    $.ajax({
        datatype: 'json',
        url: '/OficioInspeccion/ConsultaInspeccionesAvsec',
        type: 'POST',
        contentType: "application/json",
        data: JSON.stringify({ In_Tipo_Actividad_DS: $("#CT_GENM_ACTIVIDAD_DS_XID_TIPO_ACTIVIDAD_DS").val(), In_Ciudad: $("#CT_GENM_ACTIVIDAD_DS_XID_CIUDAD").val(), In_Persona_Juridica: $("#CT_GENM_ACTIVIDAD_DS_XID_PERSONA_JURIDICA").val(), In_Giro: $("#CT_GENM_ACTIVIDAD_DS_XID_GIRO").val(), In_Habilitacion: $("#CT_GENM_ACTIVIDAD_DS_XID_HABILITACION").val(), In_Ano: $("#XID_ANO").val(), In_Mes: $("#ID_MES").val() }),
        beforeSend: function () {
            bloquoteObject();
        },
        success: function (data) {
            //console.log(data);
            
            var dataSource = new kendo.data.DataSource({
                batch: true,
                //pageSize: 20,
                data: data.l_T_Genm_Inspeccion_Avsec,
                schema: {
                    model: {
                        id: "ID_INSPECCION",
                        fields: {
                            ID_INSPECCION: { editable: false, nullable: true }
                        }
                    }
                }
            });


            var grid = $("#gridListarInspeccionAvsec").kendoGrid({

                //autoBind: false,
                dataSource: dataSource,
                scrollable: true,
                //pageable: true,
                height: 250,
                columns: [
                    {
                        title: "<input type='checkbox' class='selectAllId' />",
                        width: 80,
                        template: "<input type='checkbox' class='checkboxId' />"
                    }, {
                        field: "ID_INSPECCION",
                        width: 90,
                        title: "ID_INSPECCION",
                        hidden: true
                    }, {
                        field: "XINSPECCION",
                        width: 90,
                        title: "XINSPECCION",
                        hidden: true
                    }, {
                        field: "ID_ACTIVIDAD_DS",
                        width: 90,
                        title: "ID_ACTIVIDAD_DS",
                        hidden: true
                    }, {
                        field: "DES_TIPO_INSPECCION",
                        title: "TIPO INSPECCION",
                        flex: 1
                    }, {
                        field: "XFECHA_INICIO",
                        width: 120,
                        title: "FECHA INICIO"
                    }, {
                        field: "XFECHA_FIN",
                        width: 120,
                        title: "FECHA FIN"
                    }]
            }).data("kendoGrid");

            //bind click event to the checkbox
            grid.table.on("change", ".checkboxId", selectRowAvsecListID);


            $(".selectAllId").click(function () {
                grid.refresh();
                var checkbox = $(this);
                checkAllCheckIdList(checkbox);

            });

            desbloqObject();


        }
    }).fail(function (jqxhr, textStatus, error) {
        var err = textStatus + ', ' + error;
        console.log("Request Failed: " + err);
        desbloqObject();
    });

}


function checkAllCheckIdList(ele) {
    //console.log(ele);
    var grid = $('#gridListarInspeccionAvsec').data('kendoGrid');
    grid.table.find("tr")
                .find("td:first input")
                .attr("checked", ele.is(":checked"))
                .trigger("change")
    ;
}
