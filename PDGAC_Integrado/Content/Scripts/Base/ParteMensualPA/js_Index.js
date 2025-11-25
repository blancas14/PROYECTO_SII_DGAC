$(document).ready(function () {

    $('#txtMatricula').keypress(function (e) {
        if (e.keyCode == 13) {
            cargarMatricula();
        }
    });

    
    $("#btnBuscarBandejaEmpresa").click(function () {
    
        cargarMatricula();
    });

    $("#btnLimpiarConsulEmpresa").click(function () {
    
        $("#txtMatricula").val('');
        $("#txtSerie").val('');    
        $("#divMessage").val('');
        $("#divAeronave").html('');
    });
    

    
});

function cargarMatricula() {

    var matricula = $("#txtMatricula").val();
    var serie = $("#txtSerie").val();
    
    if ($.trim(matricula) == "") {
        bootbox.alert("Debe ingresar una matrícula valida");
    }else{

        $.ajax({
            type: 'GET',
            url: '/ParteMensualPA/CargarDatosAeronave',
            data: {
                objtxtMatricula: matricula,
                objtxtSerie: serie
            },
            datatype: "html",
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {
                $('#divAeronave').html(data);
                desbloqObject();
            },
            error: function (request, status, error) {
                alert('error');
                desbloqObject();
            }
        });

    }
    


}

$(document).on("click", "#btnEnviareAeronave", function () {
    
    var Id_Aeronave = $("#T_Genm_Aeronave_PA_XAERONAVE_PA").val();
    var Id_Aeronave_Bandeja = $(this).data('idaeronavebandeja');
    var Id_Bandeja = $(this).data('idbandeja');
    var Id_Empresa = $(this).data('idpersonajuridica');

    bootbox.confirm("¿Desea remitir la información consignada a la DGAC para su verificación ?", function (res) {
        if (res) {
            var ListBandeja = [];            
            var T_GEND_AERONAVE_PA_BANDEJA = {
                ID_AERONAVE_PA_BANDEJA: 0,
                ID_AERONAVE_PA: 0,
                ID_BANDEJA: 0,
                ID_SITUACION_BANDEJA: 0,
                ID_USUARIO_ENVIO: null,
                ID_USUARIO_ORIGEN: null,
                PASOS: 0,
                FLG_RECEPCIONADO: null,
                FEC_RECEPCIONADO: null,
                FLG_ESTADO: null,
                ID_USUARIO_REG: null,
                FEC_REG: null,
                ID_USUARIO_ACT: null,
                FEC_ACT: null,
                XID_AERONAVE_PA_BANDEJA: Id_Aeronave_Bandeja,
                XID_AERONAVE_PA: Id_Aeronave,
                XID_BANDEJA: Id_Bandeja,
                XID_SITUACION_BANDEJA: 0,
                XID_USUARIO_ENVIO: 0,
                XID_USUARIO_ORIGEN: 0
            }
            ListBandeja.push(T_GEND_AERONAVE_PA_BANDEJA);
            
            console.log(ListBandeja);

            $.ajax({
                datatype: 'json',
                contentType: "application/json",
                url: '/EnviarRegistroPADM/SaveRegistroPA',
                type: 'POST',
                data: JSON.stringify({ objBandeja: ListBandeja, Persona_Juridica: Id_Empresa }),
                beforeSend: function () {
                    bloquoteObject();
                },
                success: function (data) {

                    console.log(data);
                    if (!data.rpta) {
                        errorAddModelo("divError", "ulListaError", data.errores);
                    } else {
                        $("#btnBuscarBandejaEmpresa").trigger("click");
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

$(document).on("click", "#btnRegParteAeronave", function () {
    var Id_Aeronave = $("#T_Genm_Aeronave_PA_XAERONAVE_PA").val();

    var url = '/ParteMensualPA/ListaDatosParteAeronave?Index=' + Id_Aeronave;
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


$(document).on("click", "#btnRegParteMotor", function () {

    var Id_Aeronave = $("#T_Genm_Aeronave_PA_XAERONAVE_PA").val();
    var Id_Motor = $(this).data('motor');
    var Id_Item = $(this).data('item');

    var url = '/ParteMensualPA/ParteMotor?Index=' + Id_Motor + '&Xindex=' + Id_Aeronave + '&Item=' + Id_Item;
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

$(document).on("click", "#btnRegCambioMotor", function () {

    var Id_Aeronave = $("#T_Genm_Aeronave_PA_XAERONAVE_PA").val();
    var Id_Motor = $(this).data('motor');
    var Id_Item = $(this).data('item');
    var Serie_Actual = $(this).data('seriemotor');

    var url = '/ParteMensualPA/CambioMotor?Index=' + Id_Motor + '&Xindex=' + Id_Aeronave + '&Item=' + Id_Item + '&Serie=' + Serie_Actual;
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

$(document).on("click", "#btnRegParteHelice", function () {

    var Id_Aeronave = $("#T_Genm_Aeronave_PA_XAERONAVE_PA").val();
    var Id_Helice = $(this).data('helice');
    var Id_Item = $(this).data('item');

    var url = '/ParteMensualPA/ParteHelice?Index=' + Id_Helice + '&Xindex=' + Id_Aeronave + '&Item=' + Id_Item;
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

$(document).on("click", "#btnRegCambioHelice", function () {

    var Id_Aeronave = $("#T_Genm_Aeronave_PA_XAERONAVE_PA").val();
    var Id_Contregistro = $("#T_Genm_Aeronave_PA_XCONTREGISTRO").val();
    var Id_Helice = $(this).data('helice');
    var Id_Item = $(this).data('item');

    var url = '/ParteMensualPA/CambioHelice?XHELICES=' + Id_Helice + '&XCONTREGISTRO=' + Id_Contregistro + '&Item=' + Id_Item;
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

$(document).on("click", "#btnRegCambioMatricula", function () {
    var Id_Aeronave = $("#T_Genm_Aeronave_PA_XAERONAVE_PA").val();

    var url = '/ParteMensualPA/CambioMatricula?XAERONAVEPA=' + Id_Aeronave;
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

$(document).on("click", "#btnVerCambioMatricula", function () {
    var Id_Aeronave = $("#T_Genm_Aeronave_PA_XAERONAVE_PA").val();
    var Id_Matricula = $(this).data('matricula');
        
    var url = '/ParteMensualPA/CambioMatricula?XAERONAVEPA=' + Id_Aeronave + '&INDEXCAMBIO=' + Id_Matricula;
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

$(document).on("click", "#btnRegCambioPropietario", function () {
    var Id_Aeronave = $("#T_Genm_Aeronave_PA_XAERONAVE_PA").val();
    var Id_Persona_Juridica = $('#T_Genm_Aeronave_PA_XPERSONAJURIDICA').val();

    var url = '/ParteMensualPA/CambioPropietario?XPERSONAJURIDICA=' + Id_Persona_Juridica + '&XAERONAVEPA=' + Id_Aeronave;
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

$(document).on("click", "#btnVerCambioPropietario", function () {
    var Id_Aeronave = $("#T_Genm_Aeronave_PA_XAERONAVE_PA").val();
    var Id_Persona_Juridica = $('#T_Genm_Aeronave_PA_XPERSONAJURIDICA').val();
    var Id_Propietario = $(this).data('propietario');

    var url = '/ParteMensualPA/CambioPropietario?XPERSONAJURIDICA=' + Id_Persona_Juridica + '&XAERONAVEPA=' + Id_Aeronave + '&INDEXCAMBIO=' + Id_Propietario;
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