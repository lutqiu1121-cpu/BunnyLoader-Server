#include <stddef.h>
static char thread_token = 1;
void *il2cpp_thread_current(void) { return &thread_token; }
