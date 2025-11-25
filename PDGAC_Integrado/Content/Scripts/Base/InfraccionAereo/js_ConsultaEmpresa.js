$(document).ready(function () {
    
        //ESTABLECE EL CAMPO NUMERICO
        function campoNumero(e) {
            key = e.keyCode || e.which;
            tecla = String.fromCharCode(key).toLowerCase();
            letras = "0123456789";
            especiales = "8-37-39-46";

            tecla_especial = false
            for (var i in especiales) {
                if (key == especiales[i]) {
                    tecla_especial = true;
                    break;
                }
            }

            if (letras.indexOf(tecla) == -1 && !tecla_especial) {
                return false;
            }
        }

        //EVENTO KEYPRESSED PARA LA BUSQUEDA DE PERSONAS JURIDICAS
        $('#txtfiltrors').typeahead({
            source: function (query, process) {
                return $.getJSON(
                    '/PersonaJuridica/ListaPersonaJuridica',
                    { filtro: query },
                    function (data) {
                        var dato = [];
                        $.each(data.l_Autocomplete, function (index, item) {
                            dato.push({
                                label: item.label,
                                value: item.value
                            });

                        });
                        return process(dato);

                    });
            },
            displayText: function (item) { return item.label; }
        });

    
        CargarGridEmpresa();
    

});



$("#btnBuscarEmpresa").click(function () {

    CargarGridEmpresa();

});

function CargarGridEmpresa() {

    $("#gridEmpresa").html('');


        var dataSource = new kendo.data.DataSource({
            transport: {
                read: {
                    type: "POST",
                    url: "/InfraccionAereo/ListarPersonaJuridica",
                    contentType: "application/json",
                    dataType: 'json'
                },
                parameterMap: function (options, operation) {
                    return JSON.stringify({ objRazonSocial: $('#txtfiltrors').val(), objRuc: $('#txtfiltroruc').val(), page: options.page, pageSize: options.pageSize });
                }
            },
            schema: {
                data: "DATA",
                total: "TOTAL",
                type: 'json',
                model: {
                    fields: {
                        XPERSONAJURIDICA: { type: "string" },
                        RAZON_SOCIAL: { type: "string" },
                        RUC: { type: "string" },
                        FLG_ESTADO: { type: "boolean" }


                    }
                }
            },
            pageSize: 10,
            serverPaging: true,
            serverFiltering: true,
            serverSorting: true
        });

        var grid = $("#gridEmpresa").kendoGrid({

            dataSource: dataSource,
            scrollable: true,
            pageable: true,
            selectable: "multiple",
            //height: 400,
            columns: [
                {
                    field: "XPERSONAJURIDICA",
                    title: "XPERSONAJURIDICA",
                    hidden: true
                }, {
                    field: "RAZON_SOCIAL",
                    title: "RAZON_SOCIAL",
                    flex: 1
                }, {
                    field: "RUC",
                    title: "RUC",
                    flex: 1
                }, {
                    field: "FLG_ESTADO",
                    title: "ACTIVO",
                    template: "# if (FLG_ESTADO == true) {# <input type='checkbox' checked='checked' disabled='disabled'/> # } else {# <input type='checkbox' disabled='disabled'/> #} #",
                    width: 150
                }]
        }).data("kendoGrid");

        $("#gridEmpresa").dblclick(function () {
            var dataDetalleEmpresasolicitante = $("#gridEmpresa").data("kendoGrid");
            var itemDataEmpresaSolicitante = dataDetalleEmpresasolicitante.dataItem(dataDetalleEmpresasolicitante.select());

            var nombre_empresa_Infractora = itemDataEmpresaSolicitante.RAZON_SOCIAL;
            var xid_empresa = itemDataEmpresaSolicitante.XPERSONAJURIDICA;
            var ruc_empresa = itemDataEmpresaSolicitante.RUC;

            $("#XID_PERSONA_JURIDICA").val(xid_empresa);
            $("#TXT_NOMBRE_INFRACTOR").val(nombre_empresa_Infractora);
            $("#TXT_DOCUMENTO_INFRACTOR").val(ruc_empresa);

                $.ajax({
                    dataType: "json",
                    url: "/InfraccionAereo/EvaluaRepresentante",
                    data: {
                        XID_INFRACTOR: xid_empresa
                    },
                    success: function (data) {
                        var representante = data;

                        $("#TXT_REPRESENTANTE_INFRACTOR").val(representante);

                    }
                });

                _SelectCategoria(xid_empresa);
                /*
                $.ajax({
                    dataType: "json",
                    url: "/InfraccionAereo/EvaluaCategoriaEmpresa",
                    data: {
                        XID_INFRACTOR: xid_empresa
                    },
                    success: function (data) {
                        var categoria = data;

                        $("#TXT_CONDICION_INFRACTOR").val(categoria);

                    }
                });
                */

            
            $("#contenedor2").modal('hide');
        });

    }



//LIMPIAR LOS PARAMETROS DE ENTRADA
$("#btnLimpiar").click(function () {

    $("#txtfiltrors").val("");
    $("#txtfiltroruc").val("");

    CargarGridEmpresa();

    $("#txtfiltrors").focus();

});