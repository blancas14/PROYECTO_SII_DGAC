
$(document).ready(function () {
    $(window).load(function () {

        cargarGridContacto();
        

        $("#btnBuscarContacto").click(function () {
            cargarGridContacto();
        });

        $("#addModifyContacto").click(function () {


            var dataDetalleContacto = $("#gridContactos").data("kendoGrid");
            var itemDataContacto = dataDetalleContacto.dataItem(dataDetalleContacto.select());
            if (itemDataContacto != undefined) {


                var url = $(this).attr('data-url') + '?Contacto=' + itemDataContacto.XCONTACTO;
                console.log(url);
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

        $("#addEliminarContacto").click(function () {

            var dataDetalleContacto = $("#gridContactos").data("kendoGrid");
            var itemDataContacto = dataDetalleContacto.dataItem(dataDetalleContacto.select());
            if (itemDataContacto != undefined) {
                bootbox.confirm("¿Desea eliminar al contacto?", function (res) {
                    if (res) {
                        $.ajax({
                            datatype: 'json',
                            contentType: "application/json",
                            url: '/Contacto/EliminaContacto',
                            type: 'POST',
                            data: JSON.stringify({ contacto: itemDataContacto.XCONTACTO }),
                            beforeSend: function () {
                            },
                            success: function (data) {
                                console.log(data);
                                if (!data.rpta) {
                                } else {
                                    bootbox.alert("El contacto se elimino correctamente!");
                                    cargarGridContacto();
                                }
                            }
                        }).fail(function (jqxhr, textStatus, error) {
                            var err = textStatus + ', ' + error;
                            console.log("Request Failed: " + err);
                            desbloqObject();
                        });
                    }
                });
            }
            else {
                bootbox.alert("Seleccione un registro de la tabla");
            }

        });
        cargarGridContactoSUNAT1();
    });    

    
    $("#gridContactosSUNAT").on("click", ".k-grid-AgregarContacto", function (e) {


        e.preventDefault();
        var grid = $("#gridContactosSUNAT").data("kendoGrid");
        var dataItem = grid.dataItem($(e.currentTarget).closest("tr"));
        console.log(dataItem);


        var T_GENM_CONTACTO = {
            XTIPO_DOCUMENTO: dataItem.XTIPO_DOCUMENTO,
            TIPO_DOCUMENTO: dataItem.TIPO_DOCUMENTO,
            NUMERO_DOCUMENTO: dataItem.NUMERO_DOCUMENTO,
            NOMBRES: dataItem.NOMBRES,
            STR_FEC_NAC: dataItem.STR_FEC_NAC,
            STR_FECDESDE: dataItem.STR_FECDESDE,
            XCARGO: dataItem.XCARGO,
            CARGO_DESCRIPCION: dataItem.CARGO_DESCRIPCION
        }

        
        var url = "/Contacto/ContactoSUNAT";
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
            datatype: 'json',
            contentType: "application/json",
            url: '/Contacto/ContactoSUNAT',
            type: 'POST',
            data: JSON.stringify({ o_T_GENM_CONTACTO: T_GENM_CONTACTO }),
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

    
});


function cargarGridContactoSUNAT1() {

    $("#gridContactosSUNAT").html('');

    var RazonSocial = $.trim($("#lblRazonSocial").html());

    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                type: "POST",
                url: "/PersonaJuridicaCert/BuscarRepLegales",
                contentType: "application/json",
                dataType: 'json'
            },
            parameterMap: function (options, operation) {
                return JSON.stringify({
                    ruc: $('#RUC').val()
                });
            }
        },
        schema: {
            data: "L_GENM_CONTACTO_SUNAT",
            total: "pageSize",
            type: 'json',
            model: {
                fields: {
                    XTIPO_DOCUMENTO: { type: "string" },
                    TIPO_DOCUMENTO: { type: "string" },
                    NUMERO_DOCUMENTO: { type: "string" },
                    NOMBRES: { type: "string" },
                    STR_FEC_NAC: { type: "string" },
                    STR_FECDESDE: { type: "string" },
                    XCARGO: { type: "string" },
                    CARGO_DESCRIPCION: { type: "string" }
                    
                }
            }
        },
        //pageSize: 5,
        serverPaging: true,
        serverFiltering: true,
        serverSorting: true
    });

    var count = 0;
    var grid = $("#gridContactosSUNAT").kendoGrid({

        dataSource: dataSource,
        scrollable: true,
        pageable: false,
        dataBound: function () {
            count = grid.dataSource.total();
            var msms = 'Se encontraron ' + count + ' Contactos';
            $("#lbl_Count").html(msms);
        },
        height: 250,
        //toolbar: "Se encontraron " + count + " contactos",
        columns: [
            {
                title: "<div align=center><strong>...</strong></div>",
                template: "<div align=center> " +
                          "<a class='btn btn-primary btn-xs k-grid-AgregarContacto' data-toggle='tooltip' data-placement='bottom' title='AGREGAR A " + "#=NOMBRES#" + " A LOS CONTACTOS DE " + RazonSocial + "'><span class='fa fa-plus'></span>&nbsp;<span class='fa fa-user'></span></a> " +
                          "</div>",
                width: 50
            },{
                field: "TIPO_DOCUMENTO",
                title: "<div align=center><strong>DOCUMENTO</strong></div>",
                width:200
            }, {
                field: "NUMERO_DOCUMENTO",
                title: "<div align=center><strong>Nro.<br>DOCUMENTO</strong></div>",
                width: 100
            }, {
                field: "NOMBRES",
                title: "<div align=center><strong>NOMBRE</strong></div>",
                width: 350
            }, {
                field: "CARGO_DESCRIPCION",
                title: "<div align=center><strong>CARGO</strong></div>",
                width: 250
            }, {
                field: "STR_FECDESDE",
                title: "<div align=center><strong>FECHA DESDE</strong></div>",
                width: 120
            }]
    }).data("kendoGrid");


    
}




function cargarGridContacto() {

    $("#gridContactos").html('');

    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                type: "POST",
                url: "/PersonaJuridicaCert/ListarContacto",
                contentType: "application/json",
                dataType: 'json'
            },
            parameterMap: function (options, operation) {
                return JSON.stringify({
                    IDPERSONAJURIDICA: $('#XPERSONAJURIDICA').val(),
                    filtro_Nombre: $('#txtfiltroNom').val(),
                    filtro_Apellidos: $('#txtfiltroApe').val(),
                    page: options.page,
                    pageSize: options.pageSize
                });
            }
        },
        schema: {
            data: "L_GENM_CONTACTO",
            total: "pageSize",
            type: 'json',
            model: {
                fields: {
                    XCONTACTO: { type: "string" },
                    XPERSONA_NATURAL: { type: "string" },
                    XPERSONA_JURIDICA: { type: "string" },
                    NOMBRES: { type: "string" },
                    APELLIDOS: { type: "string" },
                    CORREO: { type: "string" },
                    CARGO_DESCRIPCION: { type: "string" },
                    DIRECCION: { type: "string" },
                    TELEFONO: { type: "string" },
                    TELEFONO_ADICIONAL: { type: "string" },
                    NUMERO_DOCUMENTO: { type: "string" },
                    TIPO_DOCUMENTO: { type: "string" }
                    //FLG_ESTADO: { type: "boolean" }
                }
            }
        },
        pageSize: 10,
        serverPaging: true,
        serverFiltering: true,
        serverSorting: true
    });

    var grid = $("#gridContactos").kendoGrid({

        dataSource: dataSource,
        scrollable: true,
        pageable: true,
        selectable: "simple",
        //height: 400,
        columns: [
            {
                field: "XCONTACTO",
                title: "ID_CONTACTO",
                hidden: true
            }, {
                field: "XPERSONA_NATURAL",
                title: "ID_PERSONA_NATURAL",
                hidden: true
            }, {
                field: "XPERSONA_JURIDICA",
                title: "ID_PERSONA_JURIDICA",
                hidden: true
            }, {
                field: "TIPO_DOCUMENTO",
                title: "<div align=center><strong>T. DOCUMENTO</strong></div>",
                width: 120
            }, {
                field: "NUMERO_DOCUMENTO",
                title: "<div align=center><strong>NRO. DOCUMENTO</strong></div>",
                width: 150
            }, {
                template: "<div align=left> " +
                          "#=APELLIDOS#" + "  " + "#=NOMBRES#" +
                          "</div>",
                title: "<div align=center><strong>APELLIDOS Y NOMBRES</strong></div>",
                width: 300
            }, {
                field: "CARGO_DESCRIPCION",
                title: "<div align=center><strong>CARGO</strong></div>",
                width: 250
            }, {
                field: "DIRECCION",
                title: "<div align=center><strong>DIRECCIÓN</strong></div>",
                width: 250
            }, {
                field: "CORREO",
                title: "<div align=center><strong>CORREO</strong></div>",
                width: 200
            }, {
                title: "<div align=center><strong>TELEFONOS</strong></div>",
                template: "<div align=left> " +
                         "#=TELEFONO#" + " / " + "#=TELEFONO_ADICIONAL#" +
                         "</div>",
                width: 150
            }]
    }).data("kendoGrid");

}