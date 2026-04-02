#include <cstddef>
#include <new>
#include <utility>
#include <vector>

class PointManager {
public:
    void AddPoint(int x, int y) {
        points_.emplace_back(x, y);
    }

    bool RemovePoint(int index) {
        if (index < 0 || static_cast<std::size_t>(index) >= points_.size()) {
            return false;
        }

        points_.erase(points_.begin() + index);
        return true;
    }

    bool GetPoint(int index, int* x, int* y) const {
        if (index < 0 || static_cast<std::size_t>(index) >= points_.size() || x == nullptr || y == nullptr) {
            return false;
        }

        *x = points_[index].first;
        *y = points_[index].second;
        return true;
    }

    int Count() const {
        return static_cast<int>(points_.size());
    }

private:
    std::vector<std::pair<int, int>> points_;
};

extern "C" {

void* CreatePointManager() {
    try {
        return new PointManager();
    } catch (...) {
        return nullptr;
    }
}

void DestroyPointManager(void* manager) {
    delete static_cast<PointManager*>(manager);
}

void PointManager_AddPoint(void* manager, int x, int y) {
    if (manager == nullptr) {
        return;
    }

    static_cast<PointManager*>(manager)->AddPoint(x, y);
}

int PointManager_RemovePoint(void* manager, int index) {
    if (manager == nullptr) {
        return 0;
    }

    return static_cast<PointManager*>(manager)->RemovePoint(index) ? 1 : 0;
}

int PointManager_GetPoint(void* manager, int index, int* x, int* y) {
    if (manager == nullptr) {
        return 0;
    }

    return static_cast<PointManager*>(manager)->GetPoint(index, x, y) ? 1 : 0;
}

int PointManager_Count(void* manager) {
    if (manager == nullptr) {
        return 0;
    }

    return static_cast<PointManager*>(manager)->Count();
}

} // extern "C"
