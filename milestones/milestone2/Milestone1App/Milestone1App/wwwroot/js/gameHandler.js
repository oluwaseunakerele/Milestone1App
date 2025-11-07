$(document).ready(function () {

    // ========================================
    // LEFT-CLICK HANDLER (Reveal Cell)
    // ========================================
    $(document).on('click', '.tile.unknown', function (e) {
        e.preventDefault();

        if ($(this).hasClass('flag')) {
            console.log('Cell is flagged, click blocked');
            alert('This cell is flagged! Right-click to remove flag first.');
            return;
        }

        // Get cell position and game ID from data attributes
        var row = $(this).data('row');
        var col = $(this).data('col');
        var gameId = $(this).data('game-id');

        // Show alert that AJAX is handling the click (like Activity 6)
        alert('The button click event is being handled by AJAX instead of the form submit. You clicked cell at row ' + row + ', col ' + col);

        console.log('Left-click: Row=' + row + ', Col=' + col + ', GameId=' + gameId);

        // Send AJAX request to server
        $.ajax({
            url: '/Game/CellClick',
            type: 'POST',
            data: {
                id: gameId,
                r: row,
                c: col
            },
            success: function (result) {
                console.log('AJAX Success - received HTML from server');

                // Show alert with the HTML received (like Activity 6 Figure 36)
                alert('Received HTML from server:\n\n' + result.substring(0, 200) + '...');

                // Parse the returned HTML
                var $result = $(result);

                // Update each affected cell
                $result.filter('.cell-update').each(function () {
                    var cellRow = $(this).data('row');
                    var cellCol = $(this).data('col');
                    var newCellHtml = $(this).html();

                    console.log('Updating cell at row=' + cellRow + ', col=' + cellCol);

                    $('#cell-' + cellRow + '-' + cellCol).html(newCellHtml);
                });

                var $gameStatus = $result.filter('.game-status');
                if ($gameStatus.length > 0) {
                    console.log('Game ended!');
                    $('#gameStatus').html($gameStatus.html());

                    // Disable all cells if game is over
                    $('.tile').prop('disabled', true).css('cursor', 'not-allowed');
                    $(document).off('click contextmenu', '.tile');
                    console.log('All cells disabled - game over');
                }
            },
            error: function (xhr, status, error) {
                console.error('AJAX Error:', error);
                alert('An error occurred: ' + error);
            }
        });
    });

    // ========================================
    // RIGHT-CLICK HANDLER (Toggle Flag)
    // ========================================
    $(document).on('contextmenu', '.tile', function (e) {
        e.preventDefault(); // Prevent default context menu

        // Get cell position and game ID from data attributes
        var row = $(this).data('row');
        var col = $(this).data('col');
        var gameId = $(this).data('game-id');

        // Show alert that right-click is being handled by AJAX
        alert('Right-click is being handled by AJAX. Toggling flag at row ' + row + ', col ' + col);

        console.log('Right-click (flag toggle): Row=' + row + ', Col=' + col + ', GameId=' + gameId);

        // Send AJAX request to toggle flag
        $.ajax({
            url: '/Game/ToggleFlag',
            type: 'POST',
            data: {
                id: gameId,
                r: row,
                c: col
            },
            success: function (result) {
                console.log('Flag toggled successfully');

                alert('Received HTML for flag toggle:\n\n' + result.substring(0, 200) + '...');

                $('#cell-' + row + '-' + col).html(result);
            },
            error: function (xhr, status, error) {
                console.error('AJAX Error:', error);
                alert('An error occurred: ' + error);
            }
        });
    });

    console.log('gameHandler.js loaded successfully');
});