$(function () {

    $("#cbxTipoParticipante").change(function () {
        if ($(this).val() == 'N') {
            $("#div_PN").show();
            $("#div_PJ").hide();
            $("#TXT_APELLIDO_PAERNO").focus();
        }
        else if ($(this).val() == 'J') {
            $("#div_PN").hide();
            $("#div_PJ").show();
            $("#TXT_RAZOM_SOCIAL").focus();
        }
        else {
            $("#div_PN").hide();
            $("#div_PJ").hide();
            $("#cbxTipoParticipante").val('');
        }
        CleanAllInput();
    });

});



function validaSearchFormSUNARP() {
    $("#div_InformacionSUNARPRS").html("");

    var valido = $("#SUNARP_RAZON_SOCIAL").val() && $("#SUNARP_RAZON_SOCIAL").val();

    $.blockUI({ message: '<img src="/Content/images/loading.gif">', css: { border: 'none', background: 'transparent' } });

    if (!isTrue(valido)) {
        bootbox.alert("Ingrese una Razón Social correctaa!");
        $.unblockUI();
        js_exit();
    }

    return valido;
}

function validaSearchFormSUNARPTITU() {
    $("#div_InformacionSUNARPTITU").html("");

    var result = true;
    var tipo_filtro = $("#cbxTipoParticipante").val();
    var valido_filtro = $("#cbxTipoParticipante").val() && $("#cbxTipoParticipante").val();

    var valido_N = $("#TXT_APELLIDO_PATERNO").val() && $("#TXT_APELLIDO_MATERNO").val() && $("#TXT_NOMBRE").val();
    var valido_J = $("#TXT_RAZOM_SOCIAL").val() && $("#TXT_RAZOM_SOCIAL").val();



    $.blockUI({ message: '<img src="/Content/images/loading.gif">', css: { border: 'none', background: 'transparent' } });

    if (!isTrue(valido_filtro)) {
        bootbox.alert("Seleccione el tipo de participante!");
        $.unblockUI();
        js_exit();
        result = false;
    }
    else {
        if(tipo_filtro=='N')
        {
            if (!isTrue(valido_N)) {
                bootbox.alert("Debe Ingresar los datos de la persona natural!");
                $.unblockUI();
                js_exit();
                result = false;
            }
        }
        else if(tipo_filtro='J')
        {
            if (!isTrue(valido_J)) {
                bootbox.alert("Debe ingresar los datos de la Razon Social!");
                $.unblockUI();
                js_exit();
                result = false;
            }
        }
    }


    return result;
}


function validaSearchFormSUNARPNave() {
    $("#div_InformacionSUNARPNave").html("");

    var valido = $("#TXT_NAVE").val() && $("#TXT_NAVE").val();

    $.blockUI({ message: '<img src="/Content/images/loading.gif">', css: { border: 'none', background: 'transparent' } });

    if (!isTrue(valido)) {
        bootbox.alert("Ingrese una matrícula correcta!");
        $.unblockUI();
        js_exit();
    }

    return valido;
}

function validaSearchFormSUNARPVigencia() {
    $("#div_InformacionSUNARPVigencia").html("");

    var valido = $("#cbxZonaRegistral").val() && $("#TXT_NRO_PARTIDA").val() && $("#cbxAreaRegistral").val();

    $.blockUI({ message: '<img src="/Content/images/loading.gif">', css: { border: 'none', background: 'transparent' } });

    if (!isTrue(valido)) {
        bootbox.alert("Debe Ingresar todos los datos!");
        $.unblockUI();
        js_exit();
    }

    return valido;
}

function ViewAsiento(data)
{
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
        url: '/ConsultaPide/VerAsiento',
        data: { dataAsiento: data },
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

