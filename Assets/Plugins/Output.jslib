mergeInto(LibraryManager.library, {
  Receive: function (str) {
    window.handlePlayerCalls(UTF8ToString(str));
  }

});