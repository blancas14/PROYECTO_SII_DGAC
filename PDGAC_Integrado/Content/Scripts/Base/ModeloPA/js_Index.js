$(document).ready(function () {
    $(window).load(function () {

        cargaTipoModelo();
        cargaFabricante();

        cargarGridModeloPA('');
        
        $("#btnBuscarTipoModeloPA").click(function () {

            cargarGridModeloPA($("#filtro_Descripcion").val());

        });

        $("#btnLimpiarTipoModeloPA").click(function () {
            $("#filtro_Descripcion").val('');
            $("#filtro_Tipo_Modelo").data("kendoComboBox").value('');
            $("#filtro_Fabricante").data("kendoComboBox").value('');
            cargarGridModeloPA('');
        });

        $("#addNewModeloPA").click(function () {

            var url = $(this).attr('data-url');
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

        });

        $("#addModifyModeloPA").click(function () {


            var dataDetalleModeloPA = $("#gridModeloPA").data("kendoGrid");
            var itemDataModeloPA = dataDetalleModeloPA.dataItem(dataDetalleModeloPA.select());
            if (itemDataModeloPA != undefined) {

                var url = $(this).attr('data-url') + '?Index=' + itemDataModeloPA.XMODELOPA;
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

            }
            else {
                bootbox.alert("Seleccione un registro de la tabla");
            }


        });


    });


    /*BUSQUEDA RAPIDA*/
    $('#filtro_Descripcion').typeahead({
        source: function (query, process) {

            var _t_modelo= $('#filtro_Tipo_Modelo').val();
            var _fabricante = $('#filtro_Fabricante').val();

            return $.ajax({
                datatype: 'json',
                //url: '/CargaReportesRai/ListaMatricula',
                url: '/ModeloPA/ListarModeloPAA',
                type: 'GET',
                contentType: "application/json",
                data: { Filtro: query, _t_modelo: _t_modelo, _fabricante: _fabricante },
                success: function (data) {
                    var dato = [];
                    $.each(data.l_Autocomplete, function (index, item) {
                        dato.push({
                            label: item.label,
                            value: item.value
                        });

                    });
                    return process(dato);
                }
            });

        },
        displayText: function (item) { return item.label; },
        afterSelect: function (item) {
            var _string = item.label;
            cargarGridModeloPA(_string);
        }
    });

    $('#filtro_Descripcion').keypress(function (e) {
        if (e.keyCode == 13 && $.trim($(this).val().length == 0)) {
            cargarGridModeloPA('');
        }
    });


});


function cargarGridModeloPA(string) {

    $("#gridModeloPA").html('');


    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                type: "POST",
                url: "/ModeloPA/ListarModeloPA",
                contentType: "application/json",
                dataType: 'json'
            },
            parameterMap: function (options, operation) {
                return JSON.stringify({ objDescripcion: string, objTipoModelo: $('#filtro_Tipo_Modelo').val(), objFabricante: $('#filtro_Fabricante').val(), page: options.page, pageSize: options.pageSize });
            }
        },
        schema: {
            data: "l_GENM_MODELO_PA",
            total: "pageSize",
            type: 'json',
            model: {
                fields: {
                    XMODELOPA: { type: "string" },
                    DESCRIPCION: { type: "string" },
                    DESTIPMODELPA: { type: "string" },
                    DESFABRICANTEPA: { type: "string" },
                    FLG_ESTADO: { type: "boolean" }


                }
            }
        },
        pageSize: 15,
        serverPaging: true,
        serverFiltering: true,
        serverSorting: true
    });

    var grid = $("#gridModeloPA").kendoGrid({

        dataSource: dataSource,
        scrollable: true,
        pageable: true,
        selectable: true,
        //height: 400,
        columns: [
            {
                field: "XMODELOPA",
                title: "ID_MODELO_PA",
                hidden: true
            }, {
                field: "DESTIPMODELPA",
                title: "<div style='text-align:center;'><strong>TIPO MODELO</strong></div>",
                flex: 1
            }, {
                field: "DESFABRICANTEPA",
                title: "<div style='text-align:center;'><strong>FABRICANTE</strong></div>",
                flex: 1
            }, {
                field: "DESCRIPCION",
                title: "<div style='text-align:center;'><strong>DESCRIPCIÓN</strong></div>",
                flex: 1
            }, {
                field: "FLG_ESTADO",
                title: "<div style='text-align:center;'><strong>ACTIVO ?</strong></div>",
                template: "# if (FLG_ESTADO == true) {# <input type='checkbox' checked='checked' disabled='disabled'/> # } else {# <input type='checkbox' disabled='disabled'/> #} #",
                width: 150
            }]
    }).data("kendoGrid");

}

function cargaTipoModelo() {
        
        $.ajax({
            datatype: 'json',
            url: '/ModeloPA/cargaTipoModelo',
            type: 'POST',
            beforeSend: function () {
                // bloquoteModal('frmModCiudad');
            },
            success: function (JsonResponse) {

                // desbloqModal('frmModCiudad');
               
                $("#filtro_Tipo_Modelo").html('');

                $("#filtro_Tipo_Modelo").kendoComboBox({
                    placeholder: "Seleccione Tipo Modelo",
                    dataTextField: "DESCRIPCION",
                    dataValueField: "XTIPOMODELOPA",
                    filter: "contains",
                    dataSource: JsonResponse.l_TipoModelo,
                    change: function () {

                        $("#filtro_Descripcion").val();

                        var cmb = this;
                        //alert(cmb);
                        // selectedIndex of -1 indicates custom value
                        if (cmb.selectedIndex < 0) {
                            cmb.value('');
                        } /*else {
                                onChangecb();
                            }*/
                    },

                });

                //console.log(JsonResponse.l_TipoModelo);


            }
        }).fail(function (jqxhr, textStatus, error) {
            var err = textStatus + ', ' + error;
            console.log("Request Failed: " + err);
        });
}

function cargaFabricante() {
    
    $.ajax({
        datatype: 'json',
        url: '/ModeloPA/cargaFabricante',
        type: 'POST',
        beforeSend: function () {
            // bloquoteModal('frmModCiudad');
        },
        success: function (JsonResponse) {

            // desbloqModal('frmModCiudad');
         
            $("#filtro_Fabricante").html('');

            $("#filtro_Fabricante").kendoComboBox({
                placeholder: "Seleccione Fabricante",
                dataTextField: "DESCRIPCION",
                dataValueField: "XFABRICANTEPA",
                filter: "contains",
                dataSource: JsonResponse.l_Fabricante,
                change: function () {

                    $("#filtro_Descripcion").val('');

                    var cmb = this;
                    //alert(cmb);
                    // selectedIndex of -1 indicates custom value
                    if (cmb.selectedIndex < 0) {
                        cmb.value('');
                    } /*else {
                                onChangecb();
                            }*/
                },

            });

            //console.log(JsonResponse.l_Fabricante);


        }
    }).fail(function (jqxhr, textStatus, error) {
        var err = textStatus + ', ' + error;
        console.log("Request Failed: " + err);
    });
}
