// Member Dashboard JavaScript

let selectedService = '';
let selectedTrainer = '';
let selectedDate = '';

$(document).ready(function() {
    // Service selection
    $('#serviceSelect').on('change', function() {
        selectedService = $(this).val();
        updateTrainers();
        selectedTrainer = '';
        updateBookButton();
    });

    // Date selection
    $('#bookingDate').on('change', function() {
        selectedDate = $(this).val();
        updateTrainers();
        updateBookButton();
        if (selectedDate) {
            $('#availableTrainersBadge').removeClass('d-none');
        } else {
            $('#availableTrainersBadge').addClass('d-none');
        }
    });

    // Trainer selection
    $(document).on('click', '.trainer-select-card', function() {
        $('.trainer-select-card').removeClass('selected');
        $(this).addClass('selected');
        selectedTrainer = $(this).closest('.trainer-card').data('trainer-id');
        updateBookButton();
    });

    // Book appointment
    $('#bookButton').on('click', function() {
        if (!selectedService || !selectedTrainer || !selectedDate) {
            showBookingError('Lütfen hizmet, tarih ve eğitmen seçimi yapınız.');
            return;
        }

        const appointment = {
            serviceId: selectedService,
            trainerId: selectedTrainer,
            dateTime: selectedDate
        };

        $.ajax({
            url: '/Member/BookAppointment',
            method: 'POST',
            headers: {
                'RequestVerificationToken': $('input[name="__RequestVerificationToken"]').val()
            },
            data: appointment,
            success: function(response) {
                if (response.success) {
                    window.location.href = '/Member/Dashboard?tab=appointments';
                } else {
                    showBookingError(response.message || 'Randevu alınırken bir hata oluştu.');
                }
            },
            error: function() {
                showBookingError('Randevu alınırken bir hata oluştu.');
            }
        });
    });

    // Update trainers based on service and date
    function updateTrainers() {
        if (!selectedDate) {
            // Show all trainers or filtered by service
            if (selectedService) {
                filterTrainersByService();
            }
            return;
        }

        $.ajax({
            url: '/Member/GetAvailableTrainers',
            method: 'POST',
            data: {
                dateTime: selectedDate,
                serviceId: selectedService || null
            },
            success: function(trainers) {
                displayTrainers(trainers);
            },
            error: function() {
                showBookingError('Eğitmenler yüklenirken bir hata oluştu.');
            }
        });
    }

    function filterTrainersByService() {
        // Client-side filtering by service
        // This is a simplified version - ideally should come from server
        $('.trainer-card').each(function() {
            $(this).toggle(true);
        });
    }

    function displayTrainers(trainers) {
        const container = $('#trainersContainer');
        container.empty();

        if (trainers.length === 0) {
            $('#noTrainersMessage').removeClass('d-none');
            return;
        }

        $('#noTrainersMessage').addClass('d-none');

        trainers.forEach(function(trainer) {
            const card = `
                <div class="col-12 col-sm-6 trainer-card" data-trainer-id="${trainer.id}">
                    <div class="card border trainer-select-card" style="cursor: pointer;">
                        <div class="card-body d-flex align-items-center gap-3">
                            <img src="${trainer.photoUrl || '/images/default-trainer.jpg'}" 
                                 alt="${trainer.firstName}" 
                                 class="rounded-circle" 
                                 style="width: 48px; height: 48px; object-fit: cover;" />
                            <div>
                                <div class="fw-semibold">${trainer.firstName} ${trainer.lastName}</div>
                                <div class="small text-muted">
                                    <i class="bi bi-clock"></i> ${trainer.availability}
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            `;
            container.append(card);
        });
    }

    function updateBookButton() {
        $('#bookButton').prop('disabled', !selectedService || !selectedTrainer || !selectedDate);
    }

    function showBookingError(message) {
        $('#bookingError').removeClass('d-none').text(message);
    }

    // AI Tab Functionality
    $('input[name="inputType"]').on('change', function() {
        if ($(this).val() === 'photo') {
            $('#photoInput').removeClass('d-none');
            $('#manualInput').addClass('d-none');
        } else {
            $('#photoInput').addClass('d-none');
            $('#manualInput').removeClass('d-none');
        }
    });

    // Photo upload
    $('#photoFile').on('change', function(e) {
        const file = e.target.files[0];
        if (file) {
            const reader = new FileReader();
            reader.onload = function(e) {
                $('#photoPreview').html(`
                    <img src="${e.target.result}" alt="Preview" class="rounded mb-2" style="max-height: 200px;" />
                    <p class="small text-success mb-0 fw-medium">Fotoğraf yüklendi</p>
                `);
                $('#photoPlaceholder').hide();
            };
            reader.readAsDataURL(file);
        }
    });

    // Generate AI Plan
    $('#generatePlanBtn').on('click', function() {
        const inputType = $('input[name="inputType"]:checked').val();
        const age = parseInt($('#aiAge').val());
        const weight = parseFloat($('#aiWeight').val());
        const height = parseInt($('#aiHeight').val());
        const gender = $('#aiGender').val();
        const goal = $('#aiGoal').val();

        let photoBase64 = null;
        if (inputType === 'photo') {
            const file = $('#photoFile')[0].files[0];
            if (!file) {
                alert('Lütfen bir fotoğraf seçin.');
                return;
            }
            // Photo will be converted in the controller
            photoBase64 = ''; // Will be sent via FormData
        }

        const model = {
            inputType: inputType,
            age: age,
            weight: weight,
            height: height,
            gender: gender,
            goal: goal,
            photoBase64: photoBase64
        };

        if (inputType === 'photo') {
            const formData = new FormData();
            formData.append('model', JSON.stringify(model));
            formData.append('photo', $('#photoFile')[0].files[0]);

            // Handle file upload differently
            // For now, use base64
            const reader = new FileReader();
            reader.onload = function(e) {
                model.photoBase64 = e.target.result.split(',')[1];
                sendAIRequest(model);
            };
            reader.readAsDataURL($('#photoFile')[0].files[0]);
        } else {
            sendAIRequest(model);
        }
    });

    function sendAIRequest(model) {
        $('#generatePlanBtn').prop('disabled', true).html('<span class="spinner-border spinner-border-sm me-2"></span>Yükleniyor...');
        $('#aiResultsPlaceholder').show();
        $('#aiResults').addClass('d-none');

        $.ajax({
            url: '/Member/GenerateAIPlan',
            method: 'POST',
            contentType: 'application/json',
            data: JSON.stringify(model),
            headers: {
                'RequestVerificationToken': $('input[name="__RequestVerificationToken"]').val()
            },
            success: function(response) {
                $('#generatePlanBtn').prop('disabled', false).html('<i class="bi bi-lightning"></i> Kişiye Özel Plan Oluştur');
                
                if (response.success) {
                    $('#workoutPlan').text(response.workoutPlan);
                    $('#dietPlan').text(response.dietPlan);
                    $('#aiResultsPlaceholder').hide();
                    $('#aiResults').removeClass('d-none').addClass('animate-fade-in');
                } else {
                    alert(response.errorMessage || 'Plan oluşturulamadı.');
                }
            },
            error: function() {
                $('#generatePlanBtn').prop('disabled', false).html('<i class="bi bi-lightning"></i> Kişiye Özel Plan Oluştur');
                alert('Plan oluşturulurken bir hata oluştu.');
            }
        });
    }

    // Visualize Future
    $('#visualizeFutureBtn').on('click', function() {
        const gender = $('#aiGender').val();
        const goal = $('#aiGoal').val();
        const inputType = $('input[name="inputType"]:checked').val();
        const currentBodyType = inputType === 'photo' ? 'current' : 'average';

        const model = {
            gender: gender,
            goal: goal,
            inputType: inputType
        };

        $('#visualizeFutureBtn').prop('disabled', true).html('<span class="spinner-border spinner-border-sm me-2"></span>Yükleniyor...');

        $.ajax({
            url: '/Member/GenerateGoalImage',
            method: 'POST',
            contentType: 'application/json',
            data: JSON.stringify(model),
            headers: {
                'RequestVerificationToken': $('input[name="__RequestVerificationToken"]').val()
            },
            success: function(response) {
                $('#visualizeFutureBtn').prop('disabled', false).html('<i class="bi bi-image"></i> Hedefimdeki Beni Göster (Görselleştirme)');
                
                if (response.success && response.imageUrl) {
                    $('#futureImage').attr('src', response.imageUrl);
                    $('#futureImageGoal').text('Hedef: ' + goal);
                    $('#futureImageContainer').removeClass('d-none').addClass('animate-fade-in');
                } else {
                    alert(response.message || 'Görsel oluşturulamadı.');
                }
            },
            error: function() {
                $('#visualizeFutureBtn').prop('disabled', false).html('<i class="bi bi-image"></i> Hedefimdeki Beni Göster (Görselleştirme)');
                alert('Görsel oluşturulurken bir hata oluştu.');
            }
        });
    });
});
